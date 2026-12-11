-- таблица Склады
CREATE TABLE Storehouses
(
	--номер склада 
	storehouse_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	manager VARCHAR(30) NOT NULL ---- фамилия ответственного лица
);

--таблица Покупатели
CREATE TABLE Customers
(
	customer_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, -- код покупателя
	customer_name VARCHAR(30), -- наименование покупателя
	address VARCHAR(50) NOT NULL -- адрес покупателя
);
-- таблица Отгрузки
CREATE TABLE Shipment
(
	storehouse_id INT , -- номер склада
	shipment_code INT, -- номер документа об отгрузке
	customer_id INT NOT NULL, --код покупателя
	product_id INT NOT NULL CHECK(product_id>0), -- код готового изделия
	measure VARCHAR(10)NOT NULL DEFAULT 'шт', --единица измерения
	quantity INT NOT NULL CHECK(quantity>0), --количество
	shipment_date date NOT NULL, --дата отгрузки

	PRIMARY KEY(storehouse_id, shipment_code),
	
	FOREIGN KEY(storehouse_id) REFERENCES Storehouses(storehouse_id)
		ON DELETE CASCADE
		ON UPDATE CASCADE,

	FOREIGN KEY(customer_id) REFERENCES Customers(customer_id)

);



--  триггерная функция на каскадное удаление в дочерней таблице(при удалении Customer)
CREATE OR REPLACE FUNCTION cascade_del_ship_for_trigger()
RETURNS TRIGGER AS $$
BEGIN
	--удаляем все отгрузки удаляемого покупателя
	DELETE FROM Shipment WHERE Shipment.customer_id = OLD.customer_id;
	RETURN OLD;
END;
$$ LANGUAGE plpgsql;





-- триггерная функция(валидатор данных при вставке или изменении покупателя)
CREATE OR REPLACE FUNCTION validate_customer_for_trigger()
RETURNS TRIGGER AS $$
BEGIN

	NEW.customer_name =TRIM(NEW.customer_name); --убираем пробелы по краям для наименования
	IF NEW.customer_name = '' THEN
		NEW.customer_name = NULL;
	END IF;


    NEW.address = TRIM(NEW.address);-- аналогично убираем пробелы
    IF NEW.address IS NULL OR NEW.address = '' THEN
        RAISE EXCEPTION 'Адрес не должен быть пустым';
    END IF;

    -- Вообще в MS SERVER это работает с LIKE
    IF NEW.address ~ '[^A-Za-zА-Яа-яЁё\-]' THEN -- проверка на корректный адрес
    	RAISE EXCEPTION 'Допускаются только символы кириллицы или латиницы. В названии города найдены недопустимые символы: %', NEW.address;
	END IF; 

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;


-- триггерная функция создания кода документа об отгрузки
CREATE OR REPLACE FUNCTION f_update_shipment_code_trigger()
RETURNS TRIGGER AS $$
BEGIN
	-- создается при вставке или при изменении склада для существующей отгрузки
	IF OLD IS NULL OR NEW.storehouse_id<> OLD.storehouse_id THEN
	    NEW.shipment_code = COALESCE((SELECT MAX(shipment_code)
		                         FROM Shipment AS Sh
								 WHERE Sh.storehouse_id =NEW.storehouse_id),0) +1;
	END IF;
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;





-- триггер для генерации кода документа об отгрузки
CREATE TRIGGER update_shipment_code_trigger
BEFORE INSERT OR UPDATE ON Shipment
FOR EACH ROW
EXECUTE FUNCTION f_update_shipment_code_trigger();


-- само создание триггера каскадного удаления
CREATE OR REPLACE TRIGGER cascade_del_ship
BEFORE DELETE ON Customers 
FOR EACH ROW
EXECUTE FUNCTION cascade_del_ship_for_trigger();

-- сам триггер валидатор покупателя
CREATE TRIGGER validate_customer
BEFORE INSERT OR UPDATE ON Customers
FOR EACH ROW
EXECUTE FUNCTION validate_customer_for_trigger();






-- хранимая процедура с выходными параметрами(небольшой сбор данных по коду продукта)
CREATE OR REPLACE PROCEDURE product_analytics(
	pr_product_id INT, -- входной параметр код продукта
	OUT pr_count_shipped INT, --выходной, количество отгрузок с этим продуктом
	OUT pr_sum_quantity INT, --выходной, общее количество отгруженного
	OUT pr_measure VARCHAR, -- выходной, мера продукта
	OUT pr_dist_strhs INT -- выходной, количество задействованных разных складов
)
LANGUAGE plpgsql 
AS $$
BEGIN
	SELECT 
		COUNT(Sh.shipment_code),
		COALESCE(SUM(Sh.quantity),0),
		COALESCE(MIN(Sh.measure),'?'),
		COUNT(DISTINCT Sh.storehouse_id)
	INTO pr_count_shipped, pr_sum_quantity, pr_measure, pr_dist_strhs-- кидаем в выходные параметры
	FROM Shipment AS Sh
	WHERE Sh.product_id = pr_product_id;
END;
$$;



--скалярная функция
--количество отгрузок с конкретного склада за конкретный промежуток времени
CREATE OR REPLACE FUNCTION get_count_shipments(
	f_storehouse_id INT, -- номер склада
	f_date_start DATE, --дата начала промежутка
	f_date_end DATE -- дата конца промежутка(включительно)
)
RETURNS INT --возвращаем скаляр
LANGUAGE sql
AS $$
	SELECT COUNT(Sh.storehouse_id)
	FROM Shipment AS Sh
	WHERE Sh.storehouse_id = f_storehouse_id
		AND Sh.shipment_date >= f_date_start
		AND Sh.shipment_date <= f_date_end;
$$;



--табличная функция
--общая информация о складах
CREATE OR REPLACE FUNCTION get_all_storehouses_summary()
RETURNS TABLE (
	--возвращается таблица со следующими атриибутами
	storehouse_id INT, -- номер склада
    manager VARCHAR, --материально ответственное лицо
    total_shipments INT, -- общее количество отгрузок с этого склада
    top_customer INT
)
LANGUAGE sql
AS $$
	WITH pre_res AS
	(
		SELECT 
			st.storehouse_id,
        	st.manager,
			sh.customer_id,
        	COUNT(sh.shipment_code) AS count_shipment_cust,
			ROW_NUMBER() OVER(
				PARTITION BY st.storehouse_id 
				ORDER BY COUNT(sh.shipment_code) DESC
			) AS num
    	FROM Storehouses st
    	LEFT JOIN Shipment sh ON st.storehouse_id = sh.storehouse_id
    	GROUP BY st.storehouse_id, st.manager, sh.customer_id
	)
	SELECT
		 pre_res.storehouse_id, 
		 pre_res.manager,
		 COALESCE(SUM(pre_res.count_shipment_cust), 0) ::INT,
		 COALESCE(MAX(CASE WHEN pre_res.num = 1 THEN pre_res.customer_id END), 0)
	FROM pre_res
	GROUP BY pre_res.storehouse_id, pre_res.manager;
$$;






INSERT INTO Storehouses(manager) VALUES
	('Kuznetsov'),
	('Prokofiev'),
	('Li'),
	('Minin'),
	('Salticov'),
	('Ian');
INSERT INTO Customers(customer_name, address) VALUES
	('Hovanskiy', 'Nicolsk'),
	('Gechan', 'Penza'),
	('Lao', 'Vladivostok'),
	('Gulmayarov', 'Kazan'),
	('Pavlov', 'Krasnoyarsk'),
	('Golovin', 'Kazan'),
	('Slutskiy', 'Kazan'),
	('Miheev', 'Krasnoyarsk'),
	('Lapushkin', 'Ulyanovsk'),
	('Samoylov', 'Penza'),
	('Krilov', 'Kirov');

INSERT INTO Shipment (storehouse_id, shipment_code, customer_id, product_id, measure, quantity, shipment_date) VALUES
   
    (1, 1,  1,  1, 'шт', 10, '2025-01-05'),
    (1, 2,  2,  3, 'кг', 25, '2025-05-07'),
    (1, 3,  3,  2, 'шт',  5, '2025-06-10'),
    (1, 4,  4,  4, 'м',  50, '2026-07-12'),
    (1, 5,  5,  5, 'л',  15, '2026-05-15'),

    (2, 1,  6,  6, 'шт', 20, '2024-10-18'),
    (2, 2,  7,  7, 'кг', 30, '2024-12-20'),
    (2, 3,  8,  8, 'шт',  8, '2025-01-22'),

    (3, 1, 11,  1, 'шт', 18, '2026-02-01'),
    (3, 2,  9,  3, 'кг', 22, '2026-02-03'),
    (3, 3,  10,  5, 'л',   6, '2026-03-05'),
    (3, 4,  3,  2, 'шт', 35, '2026-05-07'),
    (3, 5,  4,  4, 'м',  60, '2026-05-10'),
    (3, 6,  2,  5, 'л',   6, '2026-05-05'),
    (3, 7,  3,  2, 'шт', 35, '2026-08-07'),
    (3, 8,  4,  4, 'м',  60, '2026-08-10'),

    (4, 1,  5,  9, 'м',  28, '2026-02-12'),
    (4, 2,  6,  6, 'шт', 14, '2026-04-15'),
    (4, 3,  7,  7, 'кг', 45, '2026-04-18'),
    (4, 4,  8, 10, 'л',  10, '2026-05-20'),
    (4, 5,  9,  8, 'шт', 12, '2026-06-22'),

    (5, 1, 10,  1, 'шт', 16, '2024-03-01'),
    (5, 2, 11,  2, 'шт',  4, '2024-03-04'),
    (5, 3,  1,  3, 'кг', 20, '2024-03-06'),
    (5, 4,  6,  2, 'шт', 222, '2026-11-29'),
    (5, 5,  7,  1, 'шт', 1111111, '2026-11-29'),
    (5, 6,  4,  1, 'шт', 1111, '2026-11-29'),
	

    (6, 1,  4,  5, 'л',  17, '2025-11-14'),
    (6, 2,  5,  4, 'м',  55, '2025-12-17'),
    (6, 3,  6,  9, 'м',  33, '2026-03-20'),
    (6, 4,  7, 10, 'л',  13, '2026-03-23'),
    (6, 5,  8,  7, 'кг', 27, '2026-03-26'),
    (6, 6,  1,  9, 'м',  33, '2026-05-20'),
    (6, 7,  3, 10, 'л',  13, '2026-05-23'),
    (6, 8,  11,  7, 'кг', 27, '2026-06-26');




	CREATE VIEW all_Info AS
	SELECT
		Sh.storehouse_id,
		St.manager,
		Sh.shipment_code,
		Sh.customer_id,
		C.customer_name,
		C.address,
		Sh.product_id,
		Sh.measure,
		Sh.quantity,
		Sh.shipment_date
	FROM Shipment AS Sh
	JOIN Customers AS C ON C.customer_id = Sh.customer_id
	JOIN Storehouses AS St ON St.storehouse_id = Sh.storehouse_id







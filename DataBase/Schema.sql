---- Database schema for Sales Analytics - PostgreSQL

CREATE TABLE tbl_customer(
    customer_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    customer_code VARCHAR(50) NOT NULL UNIQUE,
    customer_name VARCHAR(250),
    customer_email VARCHAR(200),
    customer_address VARCHAR(1000),
    created_at TimeStamp  NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE tbl_product(
    product_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    product_code VARCHAR(50) NOT NULL UNIQUE,
    product_name VARCHAR(250) NOT NULL,
    category VARCHAR(100) NOT NULL,
    created_at TimeStamp  NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE tbl_region(
    region_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    region_name VARCHAR(100) NOT NULL UNIQUE,
    created_at TimeStamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE tbl_transaction_order_header(
    order_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    order_code VARCHAR(50) NOT NULL UNIQUE,
    customer_id BIGINT NOT NULL,
    order_date TimeStamp NOT NULL,
    payment_method VARCHAR(50),
    created_at TimeStamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_order_customer FOREIGN KEY (customer_id) REFERENCES tbl_customer(customer_id)
);


CREATE TABLE tbl_transaction_order_detail(
    order_detail_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    order_id BIGINT NOT NULL,
    product_id BIGINT NOT NULL,
    region_id BIGINT NOT NULL,
    quantity INT NOT NULL,
    unit_price NUMERIC(18,6) NOT NULL,
    discount NUMERIC(10,2) NOT NULL,
    shipping_cost NUMERIC(18,6) NOT NULL,
    created_at TimeStamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_order_detail_header FOREIGN KEY (order_id) REFERENCES tbl_transaction_order_header(order_id),
    CONSTRAINT fk_order_detail_product FOREIGN KEY (product_id) REFERENCES tbl_product(product_id),
    CONSTRAINT fk_order_detail_region FOREIGN KEY (region_id) REFERENCES tbl_region(region_id)
);


CREATE TABLE tbl_log_data_refresh(
    log_id BIGINT PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    started_at TimeStamp NOT NULL,
    completed_at TimeStamp ,
    status VARCHAR(50) not null,
    records_count INT,
    error_msg VARCHAR(1000),
    created_at TimeStamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE INDEX idx_order_header_order_date ON tbl_transaction_order_header(order_date);

CREATE INDEX idx_order_header_customer_id ON tbl_transaction_order_header(customer_id);

CREATE INDEX idx_order_detail_order_id ON tbl_transaction_order_detail(order_id);

CREATE INDEX idx_order_detail_product_id ON tbl_transaction_order_detail(product_id);

CREATE INDEX idx_order_detail_region_id ON tbl_transaction_order_detail(region_id);
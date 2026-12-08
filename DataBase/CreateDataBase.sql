
CREATE TABLE Department (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(255) NULL,
    is_active BIT NOT NULL DEFAULT 1
);

CREATE TABLE Position (
    id INT IDENTITY(1,1) PRIMARY KEY,
    title VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(255) NULL,
    is_active BIT NOT NULL DEFAULT 1
);


CREATE TABLE Employee (
id INT IDENTITY(1000,1) PRIMARY KEY,
fullname VARCHAR(50) NOT NULL,
lastname VARCHAR(50) NOT NULL,
phone VARCHAR(15) NOT NULL,
email VARCHAR(50),
hiredate DATE NOT NULL,
salary DECIMAL(10,2) NOT NULL,
status VARCHAR(10) NOT NULL DEFAULT 'Active',
department_id INT NOT NULL,
position_id INT NOT NULL,
supervisor_id INT NULL,
CONSTRAINT FK_Employee_Department FOREIGN KEY (department_id) REFERENCES Department(id),
CONSTRAINT FK_Employee_Position FOREIGN KEY (position_id) REFERENCES Position(id),
CONSTRAINT FK_Employee_Supervisor FOREIGN KEY (supervisor_id) REFERENCES Employee(id)
);




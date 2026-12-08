

INSERT INTO Department (name, description, is_active) VALUES
('Human Resources', 'Recruitment, payroll and employee relations', 1),
('Information Technology', 'Software, infrastructure and support', 1),
('Sales', 'Commercial area and customer relations', 1),
('Finance', 'Accounting, budgets and treasury', 1),
('Marketing', 'Advertising and brand management', 1),
('Logistics', 'Warehouse and distribution', 0);

INSERT INTO Position (title, description, is_active) VALUES
('Manager', 'Leads a department', 1),
('Supervisor', 'Coordinates a team', 1),
('Analyst', 'Analyzes data and processes', 1),
('Developer', 'Builds and maintains software', 1),
('Assistant', 'Administrative support', 1),
('Sales Representative', 'Handles customer sales', 1),
('Accountant', 'Manages financial records', 1);

INSERT INTO Employee (fullname, lastname, phone, email, hiredate, salary, status, department_id, position_id, supervisor_id)
VALUES
('Maria', 'Gonzalez', '809-555-0101', 'maria.gonzalez@company.com', '2020-03-15', 85000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Human Resources'),
    (SELECT id FROM Position WHERE title = 'Manager'), NULL),

('Carlos', 'Perez', '809-555-0102', 'carlos.perez@company.com', '2019-07-01', 95000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Information Technology'),
    (SELECT id FROM Position WHERE title = 'Manager'), NULL),

('Ana', 'Martinez', '809-555-0103', 'ana.martinez@company.com', '2021-01-10', 60000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Information Technology'),
    (SELECT id FROM Position WHERE title = 'Developer'), NULL),

('Luis', 'Rodriguez', '809-555-0104', 'luis.rodriguez@company.com', '2022-05-20', 55000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Information Technology'),
    (SELECT id FROM Position WHERE title = 'Developer'), NULL),

('Sofia', 'Ramirez', '809-555-0105', NULL, '2021-09-05', 48000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Sales'),
    (SELECT id FROM Position WHERE title = 'Sales Representative'), NULL),

('Jorge', 'Diaz', '809-555-0106', 'jorge.diaz@company.com', '2018-11-12', 90000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Sales'),
    (SELECT id FROM Position WHERE title = 'Manager'), NULL),

('Laura', 'Torres', '809-555-0107', 'laura.torres@company.com', '2020-06-30', 58000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Finance'),
    (SELECT id FROM Position WHERE title = 'Accountant'), NULL),

('Pedro', 'Sanchez', '809-555-0108', 'pedro.sanchez@company.com', '2023-02-14', 42000.00, 'Inactive',
    (SELECT id FROM Department WHERE name = 'Marketing'),
    (SELECT id FROM Position WHERE title = 'Assistant'), NULL);


UPDATE Employee
SET supervisor_id = (SELECT id FROM Employee WHERE fullname = 'Carlos' AND lastname = 'Perez')
WHERE fullname IN ('Ana', 'Luis') AND lastname IN ('Martinez', 'Rodriguez');

UPDATE Employee
SET supervisor_id = (SELECT id FROM Employee WHERE fullname = 'Jorge' AND lastname = 'Diaz')
WHERE fullname = 'Sofia' AND lastname = 'Ramirez';

UPDATE Employee
SET supervisor_id = (SELECT id FROM Employee WHERE fullname = 'Maria' AND lastname = 'Gonzalez')
WHERE fullname = 'Laura' AND lastname = 'Torres';


INSERT INTO Department (name, description, is_active)
SELECT v.name, v.description, v.is_active
FROM (VALUES
    ('Legal', 'Contracts and regulatory compliance', 1),
    ('Customer Support', 'Customer service and claims', 1),
    ('Research and Development', 'Product innovation', 1),
    ('Operations', 'Daily business operations', 1)
) AS v(name, description, is_active)
WHERE NOT EXISTS (SELECT 1 FROM Department d WHERE d.name = v.name);


INSERT INTO [Position] (title, description, is_active)
SELECT v.title, v.description, v.is_active
FROM (VALUES
    ('Director', 'Leads multiple departments', 1),
    ('Senior Developer', 'Leads technical development', 1),
    ('Designer', 'Creates visual and UX designs', 1),
    ('Lawyer', 'Provides legal counsel', 1),
    ('Support Agent', 'Assists customers', 1),
    ('Receptionist', 'Front desk and reception', 0)
) AS v(title, description, is_active)
WHERE NOT EXISTS (SELECT 1 FROM [Position] p WHERE p.title = v.title);


INSERT INTO Employee (fullname, lastname, phone, email, hiredate, salary, status, department_id, position_id, supervisor_id)
VALUES
('Miguel', 'Fernandez', '809-555-0109', 'miguel.fernandez@company.com', '2019-04-22', 98000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Operations'),
    (SELECT id FROM [Position] WHERE title = 'Director'), NULL),

('Carmen', 'Lopez', '809-555-0110', 'carmen.lopez@company.com', '2020-08-17', 72000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Legal'),
    (SELECT id FROM [Position] WHERE title = 'Lawyer'), NULL),

('Diego', 'Castillo', '809-555-0111', 'diego.castillo@company.com', '2021-03-08', 78000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Information Technology'),
    (SELECT id FROM [Position] WHERE title = 'Senior Developer'), NULL),

('Valeria', 'Mendez', '809-555-0112', 'valeria.mendez@company.com', '2022-01-24', 52000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Marketing'),
    (SELECT id FROM [Position] WHERE title = 'Designer'), NULL),

('Andres', 'Rivera', '809-555-0113', NULL, '2022-09-12', 38000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Customer Support'),
    (SELECT id FROM [Position] WHERE title = 'Support Agent'), NULL),

('Isabel', 'Morales', '809-555-0114', 'isabel.morales@company.com', '2023-05-03', 39500.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Customer Support'),
    (SELECT id FROM [Position] WHERE title = 'Support Agent'), NULL),

('Ricardo', 'Vargas', '809-555-0115', 'ricardo.vargas@company.com', '2018-02-19', 88000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Research and Development'),
    (SELECT id FROM [Position] WHERE title = 'Manager'), NULL),

('Daniela', 'Herrera', '809-555-0116', 'daniela.herrera@company.com', '2021-11-15', 61000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Research and Development'),
    (SELECT id FROM [Position] WHERE title = 'Analyst'), NULL),

('Felipe', 'Ortega', '809-555-0117', 'felipe.ortega@company.com', '2020-10-26', 47000.00, 'Inactive',
    (SELECT id FROM Department WHERE name = 'Sales'),
    (SELECT id FROM [Position] WHERE title = 'Sales Representative'), NULL),

('Gabriela', 'Núñez', '809-555-0118', 'gabriela.nunez@company.com', '2022-07-04', 56000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Finance'),
    (SELECT id FROM [Position] WHERE title = 'Analyst'), NULL),

('Héctor', 'Jimenez', '809-555-0119', 'hector.jimenez@company.com', '2023-09-18', 36000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Human Resources'),
    (SELECT id FROM [Position] WHERE title = 'Assistant'), NULL),

('Patricia', 'Cruz', '809-555-0120', 'patricia.cruz@company.com', '2019-12-02', 64000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Operations'),
    (SELECT id FROM [Position] WHERE title = 'Supervisor'), NULL),

('Sergio', 'Aguilar', '809-555-0121', 'sergio.aguilar@company.com', '2021-06-14', 59000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Information Technology'),
    (SELECT id FROM [Position] WHERE title = 'Analyst'), NULL),

('Lucia', 'Paredes', '809-555-0122', 'lucia.paredes@company.com', '2024-01-08', 44000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Marketing'),
    (SELECT id FROM [Position] WHERE title = 'Assistant'), NULL),

('Tomas', 'Silva', '809-555-0123', 'tomas.silva@company.com', '2024-03-11', 41000.00, 'Inactive',
    (SELECT id FROM Department WHERE name = 'Logistics'),
    (SELECT id FROM [Position] WHERE title = 'Assistant'), NULL),

('Natalia', 'Rojas', '809-555-0124', 'natalia.rojas@company.com', '2022-04-25', 66000.00, 'Active',
    (SELECT id FROM Department WHERE name = 'Finance'),
    (SELECT id FROM [Position] WHERE title = 'Accountant'), NULL);


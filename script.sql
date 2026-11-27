-- 1. Таблица Пользователи (Users)
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Login TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL,
    IsBlocked INTEGER DEFAULT 0,
    FailedAttempts INTEGER DEFAULT 0,
    LastLoginDate TEXT,
    MustChangePassword INTEGER DEFAULT 1
);

-- 2. Таблица Категории (Categories)
CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL
);

-- 3. Таблица Клиенты (Clients)
CREATE TABLE Clients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Phone TEXT,
    Passport TEXT
);

-- 4. Таблица Товары (Products)
CREATE TABLE Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    CategoryId INTEGER NOT NULL,
    PricePerDay REAL NOT NULL,
    Deposit REAL NOT NULL,
    Status TEXT DEFAULT 'Свободен',
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

-- 5. Таблица Договоры (Contracts)
CREATE TABLE Contracts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    ActualReturnDate TEXT,
    TotalAmount REAL NOT NULL,
    Status TEXT DEFAULT 'Активен',
    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- 6. Таблица Оплаты (Payments)
CREATE TABLE Payments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ContractId INTEGER NOT NULL,
    PaymentDate TEXT NOT NULL,
    Amount REAL NOT NULL,
    PaymentMethod TEXT NOT NULL,
    FOREIGN KEY (ContractId) REFERENCES Contracts(Id)
);

-- Добавление первоначального администратора
-- Логин: admin, Пароль: admin (позже в коде заменим на хеш)
INSERT INTO Users (Login, PasswordHash, Role) 
VALUES ('admin', 'admin', 'Администратор');
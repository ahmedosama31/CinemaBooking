-- 01_tables.sql
-- Tables with primary keys, foreign keys, UNIQUE and CHECK constraints (see docs/project-guide.md, "Relational schema").
-- Run with CinemaDB selected. Each member adds their own objects under a comment with the feature name.
-- Tables are created in an order where every table comes after the tables it points to.

USE CinemaDB;
GO

-- ===== Accounts =====

CREATE TABLE Account (
    AccountID          INT IDENTITY(1,1) PRIMARY KEY,
    Username           NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash       NVARCHAR(100) NOT NULL,            -- SHA-256 as hex, never the plain password
    FullName           NVARCHAR(100) NOT NULL,
    Email              NVARCHAR(100) NOT NULL,
    Phone              NVARCHAR(20)  NULL,
    Role               NVARCHAR(10)  NOT NULL CHECK (Role IN ('CUSTOMER', 'CLERK', 'ADMIN')),
    IsActive           BIT           NOT NULL DEFAULT 1,
    CreatedByAccountID INT           NULL,                -- the admin who made this staff account
    CHECK (Role <> 'CUSTOMER' OR CreatedByAccountID IS NULL),
    FOREIGN KEY (CreatedByAccountID) REFERENCES Account(AccountID)
);

-- ===== Movies =====

CREATE TABLE Movie (
    MovieID         INT IDENTITY(1,1) PRIMARY KEY,
    Title           NVARCHAR(200) NOT NULL,
    DurationMinutes INT           NOT NULL CHECK (DurationMinutes > 0),
    AgeRating       NVARCHAR(5)   NOT NULL CHECK (AgeRating IN ('ALL', '12+', '16+', '18+')),
    IsPublished     BIT           NOT NULL DEFAULT 0
);

CREATE TABLE Genre (
    GenreID INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE MovieGenre (
    MovieID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (MovieID, GenreID),
    FOREIGN KEY (MovieID) REFERENCES Movie(MovieID) ON DELETE CASCADE,
    FOREIGN KEY (GenreID) REFERENCES Genre(GenreID) ON DELETE CASCADE
);

-- ===== Halls and seats =====

CREATE TABLE Auditorium (
    AuditoriumID INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE SeatCategory (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50)  NOT NULL UNIQUE,
    Surcharge  DECIMAL(10,2) NOT NULL CHECK (Surcharge >= 0)
);

CREATE TABLE Seat (
    SeatID       INT IDENTITY(1,1) PRIMARY KEY,
    AuditoriumID INT         NOT NULL,
    CategoryID   INT         NOT NULL,
    RowLabel     NVARCHAR(3) NOT NULL,
    SeatNumber   INT         NOT NULL CHECK (SeatNumber > 0),
    IsUsable     BIT         NOT NULL DEFAULT 1,           -- 0 = damaged
    UNIQUE (AuditoriumID, RowLabel, SeatNumber),
    FOREIGN KEY (AuditoriumID) REFERENCES Auditorium(AuditoriumID),
    FOREIGN KEY (CategoryID) REFERENCES SeatCategory(CategoryID)
);

-- ===== Screenings =====

CREATE TABLE Screening (
    ScreeningID  INT IDENTITY(1,1) PRIMARY KEY,
    MovieID      INT           NOT NULL,
    AuditoriumID INT           NOT NULL,
    StartsAt     DATETIME      NOT NULL,
    EndsAt       DATETIME      NOT NULL,                   -- StartsAt + movie duration, saved when created
    Format       NVARCHAR(4)   NOT NULL CHECK (Format IN ('2D', '3D', 'IMAX')),
    BasePrice    DECIMAL(10,2) NOT NULL CHECK (BasePrice >= 0),
    Status       NVARCHAR(10)  NOT NULL DEFAULT 'SCHEDULED' CHECK (Status IN ('SCHEDULED', 'CANCELLED')),
    CHECK (EndsAt > StartsAt),
    FOREIGN KEY (MovieID) REFERENCES Movie(MovieID),
    FOREIGN KEY (AuditoriumID) REFERENCES Auditorium(AuditoriumID)
);

-- ===== Promotions =====

CREATE TABLE Promotion (
    PromotionID     INT IDENTITY(1,1) PRIMARY KEY,
    Code            NVARCHAR(30)  NOT NULL UNIQUE,
    Occasion        NVARCHAR(100) NOT NULL,
    DiscountPercent DECIMAL(5,2)  NOT NULL CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),
    ValidFrom       DATETIME      NOT NULL,
    ValidTo         DATETIME      NOT NULL,
    UsageLimit      INT           NOT NULL CHECK (UsageLimit > 0),
    IsActive        BIT           NOT NULL DEFAULT 1,
    CHECK (ValidTo > ValidFrom)
);

-- ===== Bookings and seats of a screening =====

CREATE TABLE Booking (
    BookingID         INT IDENTITY(1,1) PRIMARY KEY,
    ScreeningID       INT           NOT NULL,
    CustomerAccountID INT           NULL,               -- NULL for a walk-in
    SoldByAccountID   INT           NULL,               -- the clerk, NULL for online
    PromotionID       INT           NULL,
    BookedAt          DATETIME      NOT NULL DEFAULT GETDATE(),
    Status            NVARCHAR(10)  NOT NULL DEFAULT 'PENDING'
                      CHECK (Status IN ('PENDING', 'CONFIRMED', 'EXPIRED', 'CANCELLED')),
    WalkInName        NVARCHAR(100) NULL,
    WalkInPhone       NVARCHAR(20)  NULL,
    DiscountAmount    DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (DiscountAmount >= 0),
    TotalAmount       DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
    -- either a registered customer, or a walk-in with name and phone sold by a clerk
    CHECK (
        (CustomerAccountID IS NOT NULL AND WalkInName IS NULL AND WalkInPhone IS NULL)
        OR
        (CustomerAccountID IS NULL AND WalkInName IS NOT NULL AND WalkInPhone IS NOT NULL
         AND SoldByAccountID IS NOT NULL)
    ),
    FOREIGN KEY (ScreeningID) REFERENCES Screening(ScreeningID),
    FOREIGN KEY (CustomerAccountID) REFERENCES Account(AccountID),
    FOREIGN KEY (SoldByAccountID) REFERENCES Account(AccountID),
    FOREIGN KEY (PromotionID) REFERENCES Promotion(PromotionID)
);

CREATE TABLE SeatAllocation (
    AllocationID  INT IDENTITY(1,1) PRIMARY KEY,
    ScreeningID   INT          NOT NULL,
    SeatID        INT          NOT NULL,
    BookingID     INT          NULL,                    -- the booking holding the seat now
    Status        NVARCHAR(10) NOT NULL DEFAULT 'AVAILABLE'
                  CHECK (Status IN ('AVAILABLE', 'HELD', 'CONFIRMED', 'BLOCKED')),
    HoldExpiresAt DATETIME     NULL,
    UNIQUE (ScreeningID, SeatID),                     -- one row per seat per screening
    -- free or blocked seats have no booking, held or sold seats have one
    CHECK (
        (Status IN ('AVAILABLE', 'BLOCKED') AND BookingID IS NULL)
        OR
        (Status IN ('HELD', 'CONFIRMED') AND BookingID IS NOT NULL)
    ),
    -- only a held seat has an expiry time
    CHECK (
        (Status = 'HELD' AND HoldExpiresAt IS NOT NULL)
        OR
        (Status <> 'HELD' AND HoldExpiresAt IS NULL)
    ),
    FOREIGN KEY (ScreeningID) REFERENCES Screening(ScreeningID),
    FOREIGN KEY (SeatID) REFERENCES Seat(SeatID),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID)
);

-- ===== Tickets and pricing =====

CREATE TABLE Ticket (
    TicketID             INT IDENTITY(1,1) PRIMARY KEY,
    BookingID            INT           NOT NULL,
    AllocationID         INT           NOT NULL,
    ValidatedByAccountID INT           NULL,          -- the clerk who admitted it
    BasePriceAtSale      DECIMAL(10,2) NOT NULL,      -- prices copied at payment time
    SurchargeAtSale      DECIMAL(10,2) NOT NULL,
    ChargedPrice         DECIMAL(10,2) NOT NULL CHECK (ChargedPrice >= 0),
    Status               NVARCHAR(5)   NOT NULL DEFAULT 'VALID' CHECK (Status IN ('VALID', 'USED', 'VOID')),
    UsedAt               DATETIME      NULL,
    -- a used ticket has a time and a clerk, the others have neither
    CHECK (
        (Status = 'USED' AND UsedAt IS NOT NULL AND ValidatedByAccountID IS NOT NULL)
        OR
        (Status <> 'USED' AND UsedAt IS NULL AND ValidatedByAccountID IS NULL)
    ),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID),
    FOREIGN KEY (AllocationID) REFERENCES SeatAllocation(AllocationID),
    FOREIGN KEY (ValidatedByAccountID) REFERENCES Account(AccountID)
);

CREATE TABLE PricingRule (
    RuleID           INT IDENTITY(1,1) PRIMARY KEY,
    Name             NVARCHAR(100) NOT NULL,
    ValidFrom        DATE          NOT NULL,
    ValidTo          DATE          NOT NULL,
    TimeFrom         TIME          NULL,
    TimeTo           TIME          NULL,
    DayType          NVARCHAR(7)   NULL CHECK (DayType IN ('WEEKDAY', 'WEEKEND')),  -- WEEKEND = Fri and Sat
    Format           NVARCHAR(4)   NULL CHECK (Format IN ('2D', '3D', 'IMAX')),
    AdjustmentAmount DECIMAL(10,2) NOT NULL,          -- negative means a discount
    IsActive         BIT           NOT NULL DEFAULT 1,
    CHECK (ValidTo > ValidFrom),
    CHECK ((TimeFrom IS NULL AND TimeTo IS NULL) OR (TimeFrom IS NOT NULL AND TimeTo IS NOT NULL AND TimeTo > TimeFrom))
);

CREATE TABLE TicketPricingRule (
    TicketID      INT           NOT NULL,
    RuleID        INT           NOT NULL,
    AppliedAmount DECIMAL(10,2) NOT NULL,             -- the rule's amount at the time of sale
    PRIMARY KEY (TicketID, RuleID),
    FOREIGN KEY (TicketID) REFERENCES Ticket(TicketID),
    FOREIGN KEY (RuleID) REFERENCES PricingRule(RuleID)
);

-- ===== Payments and refunds =====

CREATE TABLE Payment (
    PaymentID           INT IDENTITY(1,1) PRIMARY KEY,
    BookingID           INT           NOT NULL,
    RecordedByAccountID INT           NULL,           -- the clerk, NULL for online
    AttemptedAt         DATETIME      NOT NULL DEFAULT GETDATE(),
    Amount              DECIMAL(10,2) NOT NULL CHECK (Amount >= 0),
    Method              NVARCHAR(4)   NOT NULL CHECK (Method IN ('CARD', 'CASH')),
    Status              NVARCHAR(9)   NOT NULL CHECK (Status IN ('SUCCEEDED', 'FAILED')),
    -- cash is only taken at the counter
    CHECK (Method = 'CARD' OR RecordedByAccountID IS NOT NULL),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID),
    FOREIGN KEY (RecordedByAccountID) REFERENCES Account(AccountID)
);

CREATE TABLE Refund (
    RefundID   INT IDENTITY(1,1) PRIMARY KEY,
    PaymentID  INT           NOT NULL UNIQUE,         -- one refund per payment
    RefundedAt DATETIME      NOT NULL DEFAULT GETDATE(),
    Amount     DECIMAL(10,2) NOT NULL CHECK (Amount >= 0),
    FOREIGN KEY (PaymentID) REFERENCES Payment(PaymentID)
);

-- ===== Audit log =====

CREATE TABLE AuditLog (
    AuditID         INT IDENTITY(1,1) PRIMARY KEY,
    ActorAccountID  INT            NOT NULL,          -- a clerk or an admin
    ActionAt        DATETIME       NOT NULL DEFAULT GETDATE(),
    ActionType      NVARCHAR(30)   NOT NULL CHECK (ActionType IN ('BOOKING_CANCELLED', 'SCREENING_CANCELLED',
                                       'PRICE_CHANGED', 'PROMOTION_CHANGED', 'ACCOUNT_DEACTIVATED')),
    TargetType      NVARCHAR(20)   NOT NULL CHECK (TargetType IN ('BOOKING', 'SCREENING', 'SEAT_CATEGORY',
                                       'PRICING_RULE', 'PROMOTION', 'ACCOUNT')),
    TargetReference INT            NOT NULL,          -- ID in the table named by TargetType
    OldValue        NVARCHAR(1000) NULL,              -- e.g. BasePrice=120.00
    NewValue        NVARCHAR(1000) NULL,              -- e.g. BasePrice=150.00
    FOREIGN KEY (ActorAccountID) REFERENCES Account(AccountID)
);
GO

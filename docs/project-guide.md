# Cinema Booking System: project guide

Everything the team needs in one place. Setup and the way we work are in the [README](../README.md).

## Contents

1. [Requirements](#requirements)
2. [ER design](#er-design)
3. [Relational schema](#relational-schema)
4. [Implementation checklist](#implementation-checklist)
5. [Team split](#team-split)
6. [TA feedback on the ER report](#ta-feedback-on-the-er-report)

---

## Requirements

What the course demands and what we promised in the approved proposal.
Sources: [course brief](references/course-project-brief.pdf), [Phase I proposal](references/phase1-proposal.pdf).

### Course deliverables and grading

| Phase | Deliverable | Weight | Due | Status |
|---|---|---|---|---|
| Analysis | Project proposal | 5% | Week 5 | Done, approved |
| Design | ER diagram report | 15% | Week 7 | Done, TA feedback received ([notes](#ta-feedback-on-the-er-report)) |
| Design | Database schema report | 5% | Week 13, with final delivery | To do |
| Implementation | Project delivery + demo | 75% | Week 13 | To do |

#### Database schema report must contain

1. The cover page (same format as previous reports).
2. **The corrected ER diagram**, fixed according to the TA's ER feedback. This is already done: see [ER design](#er-design).
3. A schema diagram: tables with primary keys, and foreign keys drawn as arrows to the referenced table. See [Relational schema](#relational-schema).
4. All database constraints.

#### Final delivery must contain

- `ID.txt`: team and member information.
- The schema report.
- The project files.
- **Sample data: at least 20 rows in the major tables.**
- A demo.

#### Implementation grading (75%)

| Criterion | Weight | What it means for us |
|---|---|---|
| User support | 5% | Users are stored in a DB table, not hardcoded; each has a username and password; sign up, login, logout, change password; only the first admin is created manually and can change their password; admins create other admins in the app; hashed passwords. |
| System functionality | 50% | How complete the features are for every user type. **All database access goes through the application.** |
| Reporting | 10% | Statistical reports, detailed reports on specific parts, and managerial overall reports. |
| GUI | 10% | Users are not DB experts; show names, never make users type IDs; screens organised by task, not by table. |
| Individual role | graded per person | **Each member must state exactly what their role was.** |

### Users

| User | Description |
|---|---|
| Customer | Registered visitor; manages only their own account, bookings and tickets. |
| Booking clerk | Employee; counter sales for registered and walk-in customers, cancellations, admission. |
| Administrator | Manager; programme, seating, pricing, promotions, staff, reports, audit. |

### Functional requirements (from the approved proposal)

These are the features we promised. Each one should become a screen or action in the app.

#### Customer

- [ ] C1 **Account:** register, sign in, sign out, change password.
- [ ] C2 **Browse movies:** search by title or genre; view details (duration, age rating, genres).
- [ ] C3 **Choose a screening:** compare dates, times, formats, auditoriums and prices.
- [ ] C4 **Reserve seats:** pick available seats on a seat map for one screening; see the total with its price breakdown (10-minute hold).
- [ ] C5 **Promo code:** enter one valid code at checkout and see the discount.
- [ ] C6 **Pay:** simulated payment; on success, show confirmation and ticket references.
- [ ] C7 **My bookings:** history, upcoming tickets, payment status.
- [ ] C8 **Cancel:** cancel a whole booking before the screening starts (and before any ticket is used); see the refund status.

#### Booking clerk

- [ ] K1 **Account:** sign in, sign out, change password.
- [ ] K2 **Find screenings:** search movies and times, check seat availability, quote prices.
- [ ] K3 **Counter booking:** reserve seats for a registered customer or a walk-in (name and phone); optional promo code.
- [ ] K4 **Confirm sale:** record a simulated payment (card or cash) and show the tickets.
- [ ] K5 **Find booking:** search by booking reference or by customer contact details.
- [ ] K6 **Cancel:** cancel an eligible booking, refund it, release the seats (audited).
- [ ] K7 **Validate admission:** look up a ticket reference and mark it used (opens 30 minutes before the start).

#### Administrator

- [ ] A1 **Account:** sign in, sign out, change password.
- [ ] A2 **Staff:** create clerk and admin accounts; deactivate staff (audited).
- [ ] A3 **Movies:** publish, edit and withdraw movies; manage the genre list.
- [ ] A4 **Auditoriums:** define rooms, labelled seats, seat categories and surcharges; mark seats damaged or repaired.
- [ ] A5 **Screenings:** schedule a movie in a room at a time, with a format and base price; overlapping screenings are rejected.
- [ ] A6 **Pricing rules:** adjustments by time of day, day type and format, with validity dates (audited).
- [ ] A7 **Promotions:** create codes with an occasion, discount, dates and usage limit; deactivate them (audited).
- [ ] A8 **Cancel screening:** cancel a future screening, void its tickets and refund each paid booking (audited).
- [ ] A9 **Sales reports:** date-filtered ticket sales, refunds, net revenue and occupancy by movie, genre or screening; promo code usage.
- [ ] A10 **Audit trail:** search who cancelled, changed prices or promotions, or deactivated an account, and when.

### Reports to build (10% of the grade)

Suggested set covering the three report levels the brief asks for:

| Level | Report |
|---|---|
| Statistical | Tickets sold and revenue per day/week, for a chosen date range |
| Statistical | Occupancy % per screening (sold seats / usable seats) |
| Detailed | Sales by movie and by genre; refunds per movie |
| Detailed | Promotion usage: uses vs limit, total discount given |
| Detailed | Clerk activity: counter sales, payments recorded, tickets validated per clerk |
| Managerial | Dashboard: net revenue, tickets sold, average occupancy, top movies, busiest time slots |

### Out of scope

Multiple branches, concessions, external payment services, partial cancellations and partial refunds.

---

## ER design

### Simple ER design

### 2. Problem definition

The system manages bookings for one cinema with several auditoriums. Customers choose a movie, screening and seats. Clerks handle counter sales and admission. Administrators manage screenings, seats, prices, promotions and staff accounts. Payments and refunds are simulated. Each booking covers one screening and one or more seats.

### 3. Users and privileges

| User | Privileges |
|---|---|
| Customer | Register, browse and filter movies by genre, book and pay, apply a promo code, and view or cancel own bookings. |
| Clerk | Sell tickets to registered or walk-in customers, record counter payments, find bookings, cancel eligible bookings, and validate tickets. |
| Administrator | Manage movies, genres, auditoriums, screenings, prices, promotions and staff accounts; create other admins; cancel screenings; view sales, occupancy and audit reports. |

All three roles can sign in, sign out, and change their own password. Only the first administrator is created manually. Each account has one role. Deactivation blocks login but preserves history.

### 4. Entity types and proposed attributes

The model has fifteen entity types. Customer, clerk and administrator share ACCOUNT. GENRE is kept as an entity, as in the approved proposal. Genres are a fixed list managed by administrators, so every movie uses the same spelling and genre search and filtering stay consistent. A movie can have several genres.

| Entity | Meaning | Proposed attributes |
|---|---|---|
| ACCOUNT | A customer's or employee's individual login. | **AccountID**, Username [unique], PasswordHash, FullName, Email, Phone [optional], Role, IsActive |
| MOVIE | A film shown at the cinema. | **MovieID**, Title, DurationMinutes, AgeRating, IsPublished |
| GENRE | A genre from the cinema's fixed list, such as Action or Comedy. | **GenreID**, Name [unique] |
| AUDITORIUM | A screening room. | **AuditoriumID**, Name [unique] |
| SEAT_CATEGORY | A seat class, such as standard or premium. | **CategoryID**, Name [unique], Surcharge |
| SEAT | A labelled physical seat in a room. | **SeatID**, RowLabel, SeatNumber, IsUsable |
| SCREENING | One showing of a movie at a particular time. | **ScreeningID**, StartsAt, EndsAt, Format, BasePrice, Status |
| SEAT_ALLOCATION | The current availability of one seat for one screening. | **AllocationID**, Status, HoldExpiresAt [optional] |
| BOOKING | A customer's checkout or completed reservation. | **BookingID**, BookedAt, Status, WalkInName [optional], WalkInPhone [optional], DiscountAmount, TotalAmount |
| TICKET | Admission for one booked seat, issued after payment. | **TicketID**, BasePriceAtSale, SurchargeAtSale, ChargedPrice, Status, UsedAt [optional] |
| PAYMENT | One simulated payment attempt. | **PaymentID**, AttemptedAt, Amount, Method, Status |
| REFUND | A full simulated repayment of a successful payment. | **RefundID**, RefundedAt, Amount |
| PRICING_RULE | A price adjustment that applies to matching screenings. | **RuleID**, Name, ValidFrom, ValidTo, TimeFrom [optional], TimeTo [optional], DayType [optional], Format [optional], AdjustmentAmount, IsActive |
| PROMOTION | A limited-use promotional discount code. | **PromotionID**, Code [unique], Occasion, DiscountPercent, ValidFrom, ValidTo, UsageLimit, IsActive, UsageCount [derived] |
| AUDIT_LOG | A permanent record of a sensitive staff action. | **AuditID**, ActionAt, ActionType, TargetType, TargetReference, OldValue [optional], NewValue [optional] |

Entity attributes appear on separate diagram sheets. Underlining marks a chosen key; a dashed oval marks a calculated attribute. An asterisk means optional. BookingID and TicketID also serve as the references shown to users. Username, genre Name and promo Code are unique. A seat label is unique within its auditorium.

#### Allowed values

All fixed value lists are collected here. The database restricts each attribute to its list.

| Attribute | Allowed values |
|---|---|
| ACCOUNT.Role | CUSTOMER, CLERK, ADMIN |
| MOVIE.AgeRating | ALL, 12+, 16+, 18+ |
| SCREENING.Format | 2D, 3D, IMAX (also used by PRICING_RULE.Format) |
| SCREENING.Status | SCHEDULED, CANCELLED |
| SEAT_ALLOCATION.Status | AVAILABLE, HELD, CONFIRMED, BLOCKED |
| BOOKING.Status | PENDING (seats held, not yet paid), CONFIRMED (paid), EXPIRED (hold ran out), CANCELLED |
| TICKET.Status | VALID, USED, VOID |
| PAYMENT.Method | CARD, CASH (cash only at the counter) |
| PAYMENT.Status | SUCCEEDED, FAILED |
| PRICING_RULE.DayType | WEEKDAY (Sunday to Thursday), WEEKEND (Friday and Saturday) |
| AUDIT_LOG.ActionType | BOOKING_CANCELLED, SCREENING_CANCELLED, PRICE_CHANGED, PROMOTION_CHANGED, ACCOUNT_DEACTIVATED |
| AUDIT_LOG.TargetType | BOOKING, SCREENING, SEAT_CATEGORY, PRICING_RULE, PROMOTION, ACCOUNT |

### 5. Relationships and constraints

The (min,max) beside an entity tells how many links one instance of that entity can have. For example, a MOVIE can have (0,N) screenings, while each SCREENING has (1,1) movie. N means many. A role in square brackets, also printed on the diagram, is the only account role that relationship accepts.

| Relationship | Endpoint participation | Meaning |
|---|---|---|
| SHOWS | MOVIE (0,N); SCREENING (1,1) | Each screening shows one movie. |
| CLASSIFIED_AS | MOVIE (1,N); GENRE (0,N) | Each movie has one or more genres from the fixed list. |
| CONTAINS | AUDITORIUM (0,N); SEAT (1,1) | Each seat belongs to one auditorium. |
| HAS_CATEGORY | SEAT_CATEGORY (0,N); SEAT (1,1) | Each seat has one category. |
| HOSTS | AUDITORIUM (0,N); SCREENING (1,1) | Each screening uses one auditorium. |
| HAS_POSITIONS | SCREENING (1,N); SEAT_ALLOCATION (1,1) | Each screening has one position per physical seat. |
| FOR_SEAT | SEAT (0,N); SEAT_ALLOCATION (1,1) | Each position represents one seat. |
| HOLDS | BOOKING (0,N); SEAT_ALLOCATION (0,1) | A position has at most one current booking. |
| FOR_SCREENING | SCREENING (0,N); BOOKING (1,1) | Each booking covers one screening. |
| BELONGS_TO | ACCOUNT (0,N) [CUSTOMER]; BOOKING (0,1) | A registered booking belongs to one customer account; a walk-in booking has none. |
| SOLD_BY | ACCOUNT (0,N) [CLERK]; BOOKING (0,1) | A counter booking records the clerk who sold it; an online booking has none. |
| USES | PROMOTION (0,N); BOOKING (0,1) | A booking may use one promotion. |
| ISSUES | BOOKING (0,N); TICKET (1,1) | Paid bookings issue a ticket for each seat. |
| FOR_POSITION | SEAT_ALLOCATION (0,N); TICKET (1,1) | Each ticket identifies a seat at a screening; old void tickets remain after resale. |
| VALIDATED_BY | ACCOUNT (0,N) [CLERK]; TICKET (0,1) | A used ticket records the clerk who validated it. |
| HAS_PAYMENT | BOOKING (0,N); PAYMENT (1,1) | A booking may have several payment attempts. |
| RECORDED_BY | ACCOUNT (0,N) [CLERK]; PAYMENT (0,1) | A counter payment records the clerk who took it; an online payment has none. |
| HAS_REFUND | PAYMENT (0,1); REFUND (1,1) | Each successful payment may have one full refund. |
| CREATED_BY | ACCOUNT (0,N) [ADMIN]; ACCOUNT (0,1) [CLERK or ADMIN] | A recursive link from each staff account to the admin who created it. |
| PERFORMS | ACCOUNT (0,N) [CLERK or ADMIN]; AUDIT_LOG (1,1) | Each audit record identifies the clerk or administrator who acted. |
| PRICED_BY | TICKET (0,N); PRICING_RULE (0,N) | Links a ticket to its applied rules; relationship attribute: AppliedAmount. |

Roles are fixed for an account, and every link to ACCOUNT checks the role shown above when it is saved. Customer accounts register themselves and the first admin is created manually, so they have no CREATED_BY link. All allocations and tickets of a booking must refer to its screening. Each allocation's seat must be in that screening's auditorium. The number of tickets for a paid booking equals its selected seats. A booking can have no current allocations after expiry or cancellation, so HOLDS starts at zero.

#### Traceability

The model records who did each staff step. SOLD_BY gives the clerk who sold a counter booking, RECORDED_BY the clerk who took its payment, VALIDATED_BY the clerk who admitted each ticket, and CREATED_BY the admin who created each staff account. These links are required for counter bookings, counter payments and used tickets, and empty for online sales. Cancellations, price and promotion changes and deactivations are traced through AUDIT_LOG.

### 6. Explicit assumptions and booking rules

#### 1. Holds and seat availability

Create one SEAT_ALLOCATION for each screening-seat pair. Its status is AVAILABLE, HELD, CONFIRMED or BLOCKED. An available or blocked position has no booking. A held or confirmed position has one current booking. Positions of unusable seats are created as BLOCKED.

Checkout holds all selected seats for ten minutes. The database makes the screening-seat pair unique. To avoid two customers taking a seat, every seat-changing operation locks the screening, checks availability, and updates the positions in one transaction. Expired holds are released before reuse. Payment requires at least one seat and all holds must still be valid. A failed payment does not extend a hold. After expiry the booking is EXPIRED; retrying requires a new checkout.

#### 2. Walk-in customers

Store WalkInName and WalkInPhone on BOOKING. A walk-in has no registered account, so a separate walk-in entity is unnecessary. Both fields are required for walk-ins and empty for registered bookings. Only a clerk can create a walk-in booking, so every walk-in booking has a SOLD_BY link. Customers can access only their own bookings.

#### 3. Accounts and roles

ACCOUNT stores Username, PasswordHash and Role. PasswordHash is the SHA-256 hash of the password, never the readable password. Customers register themselves; admins create staff accounts and other admins through the application, which records CREATED_BY.

#### 4. Promotions

A booking uses at most one active, valid promo code. UsageCount is calculated from bookings with successful payments; failed or unpaid bookings do not count. Refunds do not restore a use. At payment, lock the promotion, check its dates and limit, and record payment in the same transaction. This prevents simultaneous payments exceeding UsageLimit. If the discount is no longer available, ask the customer to accept a new total before payment. Do not lower a limit below its used count.

#### 5. Pricing

Start with screening BasePrice plus the seat-category Surcharge, then ADD every matching rule's AdjustmentAmount. A rule matches when all its specified time, day and format conditions match the screening start, within its validity dates. All matching rules contribute once. Apply the promo percentage to the booking subtotal afterwards.

    Seat price = max(0, base price + surcharge + matching adjustments)
    Booking total = sum(seat prices) - promo discount

Use EGP with two decimal places. Divide the discount proportionally between tickets, adjusting rounding so their prices sum to TotalAmount. Time windows and validity intervals include their start and exclude their end; use two rules for an overnight window. Recheck unpaid quotes before charging and obtain acceptance if the total changes.

#### 6. Price history

Administrators may change a screening's BasePrice, a category's Surcharge, a pricing rule or a promotion at any time, even after seats are sold. Each change is audited. It affects only new quotes and unpaid bookings, which are rechecked before payment. Paid tickets never change.

Each ticket keeps its own price breakdown from the moment of sale: BasePriceAtSale, SurchargeAtSale, AppliedAmount for each rule on PRICED_BY, and the final ChargedPrice. The ticket's share of the promo discount is the seat price from these parts minus ChargedPrice. An old ticket's price can therefore always be explained, even after the current prices change.

#### 7. Payments, refunds and amounts

PAYMENT records each attempt as SUCCEEDED or FAILED. A booking can have many attempts but at most one success; no split payments. Success confirms all its held seats and issues the tickets together. No tickets are issued for failures.

REFUND belongs to the successful PAYMENT, not directly to BOOKING. Each payment can be refunded once, enforced by a unique payment link. Refunds complete immediately in this simulated system; a refund record means refunded. Payments and tickets remain in history.

For every paid booking these amounts must be equal:

    BOOKING.TotalAmount = sum(TICKET.ChargedPrice of its tickets)
                        = sum(seat prices) - BOOKING.DiscountAmount
                        = Amount of its successful PAYMENT
    REFUND.Amount       = Amount of the refunded PAYMENT

A failed attempt stores the amount that was attempted. Each equality is checked in the transaction that records the payment or refund.

#### 8. Cancellation and admission

An entire booking can be cancelled strictly before its screening starts, as long as none of its tickets is USED. Release its seats, mark tickets VOID and fully refund a successful payment. Unpaid bookings have no refund. Repeating a cancellation does not create another refund.

Admission opens 30 minutes before StartsAt and closes at EndsAt. This lets customers take their seats before the film starts. A clerk validates a ticket only if it is VALID, its booking is paid and its screening is SCHEDULED, and then marks it USED with UsedAt and VALIDATED_BY. Because cancellation needs all tickets unused, a booking cannot be cancelled after any of its tickets has been admitted during those 30 minutes.

An administrator can cancel a screening until it starts. All its bookings are then cancelled and refunded, including bookings with used tickets, because the cinema cancelled the show. Further sales are blocked. Staff cancellations are audited.

#### 9. Seats and scheduling

RowLabel and SeatNumber provide a simple row-and-column seat map; gaps are outside this version's layout. Seat categories provide the surcharge, IsUsable marks damage, and SEAT_ALLOCATION gives availability for the selected screening. An auditorium must have usable seats before a screening is scheduled.

When a seat is marked damaged (IsUsable = false), its AVAILABLE positions in future scheduled screenings become BLOCKED in the same transaction. A held or sold position must first be resolved by cancelling its booking. When the seat is repaired (IsUsable = true), its BLOCKED positions in future scheduled screenings become AVAILABLE again. Past screenings are never changed.

SCREENING stores its movie, auditorium, start, end, format and base price. EndsAt is set to StartsAt plus the movie's DurationMinutes. It is stored on purpose: the overlap check and the admission window both use it, and it stays fixed if the movie record is edited later. Reject overlapping scheduled screenings in the same auditorium, locking the auditorium while checking and saving its schedule. Back-to-back screenings are allowed. Do not change a booked screening's movie, room or times; cancel and replace it. Keep historical seats and screenings.

#### 10. Audit, reports and implementation

Audit staff cancellations, price and promotion changes and account deactivations in the same transaction as the action. Each entry stores the actor (PERFORMS), action, time, target, and the changed values. OldValue and NewValue hold the changed fields as text, for example "BasePrice=120.00" and "BasePrice=150.00", so price and promotion changes can be reviewed.

TargetType and TargetReference cannot be a foreign key because they can point to different tables. The application validates them instead: TargetType must be one of the allowed values, and in the same transaction it checks that a row with that ID exists in that table, and is the row being changed. Audited records are never deleted, only cancelled or deactivated, so the reference stays valid. Audit entries cannot be changed or deleted through the application.

Reports use successful payments, refunds and tickets to show sales, refunds, net revenue and occupancy by movie, genre or screening. Promotion usage comes from paid bookings. State the date range and date basis of each report. These are queries, so no REPORT entity is needed.

The final application will enforce these rules in the database, not only in the interface:

- One current hold per seat: a unique screening-seat pair on SEAT_ALLOCATION, changed only inside a locking transaction.
- One successful payment per booking: the pay procedure only pays a PENDING booking.
- One refund per payment: a unique payment link on REFUND.
- Promotion limits: the promotion row is locked and its paid uses counted before a payment is saved.
- Roles and audit: role checks on every ACCOUNT link, and audit entries written in the same transaction as the action.

No branches, concessions, external payment services, partial cancellations or partial refunds are included.

### 7. References and diagrams

The overview shows all entities and relationships without entity attributes, including AppliedAmount on PRICED_BY. Account roles accepted by each relationship are printed in [brackets] inside its diamond. The following sheets show entity attributes separately.

References include the project brief, page 5, the approved Team 7 Phase I proposal, pages 2-4, and Lecture 5 Part 1, especially the ER symbol summary and (min,max) notation.

### 8. Simplification decisions

This version has fifteen entities, twenty-one relationships and eighty attributes. After TA review, GENRE was restored as an entity, clerk and creator links and audit old/new values were added, and tickets store their price breakdown. Admission opens 30 minutes before the start. Seat coordinates, duplicate reference fields and extra timestamps stay removed. Refunds complete immediately because payments and refunds are simulated.

---

## Relational schema

The ER design ([ER design](#er-design)) mapped to tables using the lecture's mapping algorithm.
This is the basis for the Database Schema Report and for the `CREATE TABLE` script.

Types are written in SQL Server style (`INT IDENTITY`, `NVARCHAR`, `BIT`, `DATETIME`). For MySQL or PostgreSQL, swap them for `AUTO_INCREMENT`/`SERIAL`, `VARCHAR`, `BOOLEAN` and `DATETIME`/`TIMESTAMP`. Money is `DECIMAL(10,2)` in EGP.

### How the ER diagram was mapped

| ER element | Mapping rule | Result |
|---|---|---|
| 15 strong entities | One table each, entity key becomes PK | 15 tables |
| 1:N relationships (SHOWS, CONTAINS, HAS_CATEGORY, HOSTS, HAS_POSITIONS, FOR_SEAT, HOLDS, FOR_SCREENING, BELONGS_TO, SOLD_BY, USES, ISSUES, FOR_POSITION, VALIDATED_BY, HAS_PAYMENT, RECORDED_BY, PERFORMS, CREATED_BY) | FK on the N side (nullable when that side's min is 0) | FK columns |
| 1:1 HAS_REFUND | FK on the total-participation side (REFUND) + UNIQUE | `Refund.PaymentID UNIQUE` |
| M:N CLASSIFIED_AS | New table with both FKs as composite PK | `MovieGenre` |
| M:N PRICED_BY with attribute AppliedAmount | New table, attribute moves into it | `TicketPricingRule` |
| Derived attribute UsageCount | Not stored; computed by query | — |

Result: **17 tables**.

### Schema diagram

```mermaid
erDiagram
    Account ||--o{ Account : "created by"
    Account ||--o{ Booking : "customer of"
    Account ||--o{ Booking : "sold by"
    Account ||--o{ Payment : "recorded by"
    Account ||--o{ Ticket : "validated by"
    Account ||--o{ AuditLog : "actor"
    Movie ||--o{ MovieGenre : ""
    Genre ||--o{ MovieGenre : ""
    Movie ||--o{ Screening : ""
    Auditorium ||--o{ Seat : ""
    SeatCategory ||--o{ Seat : ""
    Auditorium ||--o{ Screening : ""
    Screening ||--o{ SeatAllocation : ""
    Seat ||--o{ SeatAllocation : ""
    Booking |o--o{ SeatAllocation : "current hold"
    Screening ||--o{ Booking : ""
    Promotion |o--o{ Booking : ""
    Booking ||--o{ Ticket : ""
    SeatAllocation ||--o{ Ticket : ""
    Ticket ||--o{ TicketPricingRule : ""
    PricingRule ||--o{ TicketPricingRule : ""
    Booking ||--o{ Payment : ""
    Payment ||--o| Refund : ""
```

### Tables

PK = primary key, FK = foreign key → referenced table, UQ = unique. `NULL` marks optional columns; everything else is `NOT NULL`.

#### Account
| Column | Type | Key / notes |
|---|---|---|
| AccountID | INT IDENTITY | PK |
| Username | NVARCHAR(50) | UQ (compare case-insensitively) |
| PasswordHash | NVARCHAR(100) | SHA-256 hash (hex), never plain text |
| FullName | NVARCHAR(100) | |
| Email | NVARCHAR(100) | |
| Phone | NVARCHAR(20) NULL | |
| Role | NVARCHAR(10) | CHECK IN ('CUSTOMER','CLERK','ADMIN') |
| IsActive | BIT | default 1 |
| CreatedByAccountID | INT NULL | FK → Account (must be ADMIN); NULL for customers and first admin. CHECK a CUSTOMER has no creator |

#### Movie
| Column | Type | Key / notes |
|---|---|---|
| MovieID | INT IDENTITY | PK |
| Title | NVARCHAR(200) | |
| DurationMinutes | INT | CHECK > 0 |
| AgeRating | NVARCHAR(5) | CHECK IN ('ALL','12+','16+','18+') |
| IsPublished | BIT | |

#### Genre
| Column | Type | Key / notes |
|---|---|---|
| GenreID | INT IDENTITY | PK |
| Name | NVARCHAR(50) | UQ |

#### MovieGenre
| Column | Type | Key / notes |
|---|---|---|
| MovieID | INT | PK, FK → Movie |
| GenreID | INT | PK, FK → Genre |

#### Auditorium
| Column | Type | Key / notes |
|---|---|---|
| AuditoriumID | INT IDENTITY | PK |
| Name | NVARCHAR(50) | UQ |

#### SeatCategory
| Column | Type | Key / notes |
|---|---|---|
| CategoryID | INT IDENTITY | PK |
| Name | NVARCHAR(50) | UQ |
| Surcharge | DECIMAL(10,2) | CHECK >= 0 |

#### Seat
| Column | Type | Key / notes |
|---|---|---|
| SeatID | INT IDENTITY | PK |
| AuditoriumID | INT | FK → Auditorium |
| CategoryID | INT | FK → SeatCategory |
| RowLabel | NVARCHAR(3) | |
| SeatNumber | INT | CHECK > 0 |
| IsUsable | BIT | 0 = damaged |
| | | UQ (AuditoriumID, RowLabel, SeatNumber) |

#### Screening
| Column | Type | Key / notes |
|---|---|---|
| ScreeningID | INT IDENTITY | PK |
| MovieID | INT | FK → Movie |
| AuditoriumID | INT | FK → Auditorium |
| StartsAt | DATETIME | |
| EndsAt | DATETIME | CHECK EndsAt > StartsAt; = StartsAt + duration |
| Format | NVARCHAR(4) | CHECK IN ('2D','3D','IMAX') |
| BasePrice | DECIMAL(10,2) | CHECK >= 0 |
| Status | NVARCHAR(10) | CHECK IN ('SCHEDULED','CANCELLED') |

#### Promotion
| Column | Type | Key / notes |
|---|---|---|
| PromotionID | INT IDENTITY | PK |
| Code | NVARCHAR(30) | UQ (case-insensitive) |
| Occasion | NVARCHAR(100) | |
| DiscountPercent | DECIMAL(5,2) | CHECK > 0 AND <= 100 |
| ValidFrom | DATETIME | |
| ValidTo | DATETIME | CHECK ValidTo > ValidFrom |
| UsageLimit | INT | CHECK > 0 |
| IsActive | BIT | |

#### Booking
| Column | Type | Key / notes |
|---|---|---|
| BookingID | INT IDENTITY | PK; also the reference shown to users |
| ScreeningID | INT | FK → Screening |
| CustomerAccountID | INT NULL | FK → Account (must be CUSTOMER) |
| SoldByAccountID | INT NULL | FK → Account (must be CLERK); NULL for online |
| PromotionID | INT NULL | FK → Promotion |
| BookedAt | DATETIME | |
| Status | NVARCHAR(10) | CHECK IN ('PENDING','CONFIRMED','EXPIRED','CANCELLED') |
| WalkInName | NVARCHAR(100) NULL | |
| WalkInPhone | NVARCHAR(20) NULL | |
| DiscountAmount | DECIMAL(10,2) | CHECK >= 0 |
| TotalAmount | DECIMAL(10,2) | CHECK >= 0 |

CHECK: exactly one of (CustomerAccountID) or (WalkInName and WalkInPhone) is filled. Walk-in bookings require SoldByAccountID.

#### SeatAllocation
| Column | Type | Key / notes |
|---|---|---|
| AllocationID | INT IDENTITY | PK |
| ScreeningID | INT | FK → Screening |
| SeatID | INT | FK → Seat |
| BookingID | INT NULL | FK → Booking (current holder) |
| Status | NVARCHAR(10) | CHECK IN ('AVAILABLE','HELD','CONFIRMED','BLOCKED') |
| HoldExpiresAt | DATETIME NULL | |
| | | **UQ (ScreeningID, SeatID)**: one position per seat per screening |

CHECK: BookingID is NULL when Status is AVAILABLE or BLOCKED, and NOT NULL when HELD or CONFIRMED. HoldExpiresAt is NOT NULL only when HELD.

#### Ticket
| Column | Type | Key / notes |
|---|---|---|
| TicketID | INT IDENTITY | PK; also the reference shown to users |
| BookingID | INT | FK → Booking |
| AllocationID | INT | FK → SeatAllocation |
| ValidatedByAccountID | INT NULL | FK → Account (must be CLERK) |
| BasePriceAtSale | DECIMAL(10,2) | price snapshot |
| SurchargeAtSale | DECIMAL(10,2) | price snapshot |
| ChargedPrice | DECIMAL(10,2) | CHECK >= 0 |
| Status | NVARCHAR(5) | CHECK IN ('VALID','USED','VOID') |
| UsedAt | DATETIME NULL | |

CHECK: Status = 'USED' exactly when UsedAt and ValidatedByAccountID are NOT NULL.

#### PricingRule
| Column | Type | Key / notes |
|---|---|---|
| RuleID | INT IDENTITY | PK |
| Name | NVARCHAR(100) | |
| ValidFrom | DATE | |
| ValidTo | DATE | CHECK ValidTo > ValidFrom |
| TimeFrom | TIME NULL | |
| TimeTo | TIME NULL | CHECK both NULL, or both set with TimeTo > TimeFrom (a rule can't cross midnight; split it in two) |
| DayType | NVARCHAR(7) NULL | CHECK IN ('WEEKDAY','WEEKEND') |
| Format | NVARCHAR(4) NULL | CHECK IN ('2D','3D','IMAX') |
| AdjustmentAmount | DECIMAL(10,2) | may be negative (discount) |
| IsActive | BIT | |

#### TicketPricingRule
| Column | Type | Key / notes |
|---|---|---|
| TicketID | INT | PK, FK → Ticket |
| RuleID | INT | PK, FK → PricingRule |
| AppliedAmount | DECIMAL(10,2) | snapshot of the rule's amount at sale |

#### Payment
| Column | Type | Key / notes |
|---|---|---|
| PaymentID | INT IDENTITY | PK |
| BookingID | INT | FK → Booking |
| RecordedByAccountID | INT NULL | FK → Account (must be CLERK); NULL for online |
| AttemptedAt | DATETIME | |
| Amount | DECIMAL(10,2) | CHECK >= 0 |
| Method | NVARCHAR(4) | CHECK IN ('CARD','CASH') |
| Status | NVARCHAR(9) | CHECK IN ('SUCCEEDED','FAILED') |

CHECK: Method = 'CASH' requires RecordedByAccountID. One successful payment per booking: the pay procedure only pays a PENDING booking.

#### Refund
| Column | Type | Key / notes |
|---|---|---|
| RefundID | INT IDENTITY | PK |
| PaymentID | INT | FK → Payment, **UQ**: one refund per payment |
| RefundedAt | DATETIME | |
| Amount | DECIMAL(10,2) | = Payment.Amount |

#### AuditLog
| Column | Type | Key / notes |
|---|---|---|
| AuditID | INT IDENTITY | PK |
| ActorAccountID | INT | FK → Account (must be CLERK or ADMIN) |
| ActionAt | DATETIME | |
| ActionType | NVARCHAR(30) | CHECK IN ('BOOKING_CANCELLED','SCREENING_CANCELLED','PRICE_CHANGED','PROMOTION_CHANGED','ACCOUNT_DEACTIVATED') |
| TargetType | NVARCHAR(20) | CHECK IN ('BOOKING','SCREENING','SEAT_CATEGORY','PRICING_RULE','PROMOTION','ACCOUNT') |
| TargetReference | INT | ID in the table named by TargetType (validated by the app, not an FK) |
| OldValue | NVARCHAR(1000) NULL | e.g. `BasePrice=120.00` |
| NewValue | NVARCHAR(1000) NULL | e.g. `BasePrice=150.00` |

### Constraints that need more than a CHECK

These are enforced in transactions (stored procedures or the backend), as listed in [Implementation checklist](#implementation-checklist):

- **Role of linked accounts:** for example, `Booking.CustomerAccountID` must point to a CUSTOMER. A CHECK cannot look at another table, so use a trigger or check inside the transaction.
- **Consistency across tables:**
  - A booking's allocations and tickets belong to its screening.
  - An allocation's seat is in the screening's auditorium.
- **No overlapping screenings:** reject a SCHEDULED screening in the same auditorium whose time overlaps.
- **Promotion limit:** count of bookings using the promotion that have a successful payment (refunds do not give the use back) must not exceed UsageLimit (lock the promotion row).
- **Money equalities:** `TotalAmount = SUM(ChargedPrice)` = successful payment amount; `Refund.Amount = Payment.Amount`.
- **Hold expiry:** HELD allocations past HoldExpiresAt are released before any seat operation; their booking becomes EXPIRED.
- **Audit:** the log row is inserted in the same transaction as the action, and the application never updates or deletes it.

### FK delete behaviour

Use the default `NO ACTION` everywhere. Records are never deleted, only cancelled, deactivated or unpublished, so history stays intact. The one exception is `MovieGenre`, which can use `ON DELETE CASCADE` from Movie and Genre, so editing a movie's genres is a simple delete-and-insert.

---

## Implementation checklist

Things the TA said will be checked in the final delivery ([TA notes](#ta-feedback-on-the-er-report)), plus course requirements that are easy to forget.
The design is in [ER design](#er-design) and the tables are in [Relational schema](#relational-schema). Both already include every point below.

**Status:** nothing implemented yet. Tick each item when it works in the app. Who does what is in [Team split](#team-split).

### Course requirements easy to miss

- [ ] At least **20 sample rows** in the major tables: `sql/06_seed.sql`.
- [ ] Only the first admin is inserted manually (seed); every other account is created through the app (sign up, or an admin creating staff).
- [ ] Passwords are never stored plain. Format is decided: SHA-256 as upper-case hex (same as `CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', 'password'), 2)` in SQL); the backend must hash and compare.
- [ ] All DB access goes through the app; no direct table editing in the demo.
- [ ] UI shows names, not IDs; menus are organised by task (Book tickets, Validate ticket...), not by table.
- [ ] `ID.txt` with team info, plus the schema report, in the final upload.
- [ ] Each member writes down exactly what their role was.

### Tables and columns to remember

- [ ] `Genre(GenreID, Name UNIQUE)` + `MovieGenre(MovieID, GenreID)` with composite PK. Filter movies by GenreID, never by free text.
- [ ] `Booking.SoldByAccountID` (nullable FK): set for counter sales, NULL for online. Required when WalkInName is set.
- [ ] `Payment.RecordedByAccountID` (nullable FK): set for counter payments.
- [ ] `Ticket.ValidatedByAccountID` (nullable FK): set together with `UsedAt`.
- [ ] `Account.CreatedByAccountID` (nullable self FK): set for staff, NULL for customers and the first admin. A CHECK refuses a customer with a creator.
- [ ] `PricingRule.TimeFrom` / `TimeTo`: both NULL, or both set with TimeTo after TimeFrom. A late-night rule like 22:00-02:00 must be two rules (22:00-23:59 and 00:00-02:00).
- [ ] `Ticket.BasePriceAtSale`, `Ticket.SurchargeAtSale`: copy them at payment time, never recompute later.
- [ ] `AuditLog.OldValue`, `AuditLog.NewValue` (nvarchar, nullable), e.g. `BasePrice=120.00` → `BasePrice=150.00`.
- [ ] `Screening.EndsAt` is stored (StartsAt + DurationMinutes at creation time).

### Allowed values (CHECK constraints)

| Column | Values |
|---|---|
| Account.Role | CUSTOMER, CLERK, ADMIN |
| Movie.AgeRating | ALL, 12+, 16+, 18+ |
| Screening.Format / PricingRule.Format | 2D, 3D, IMAX |
| Screening.Status | SCHEDULED, CANCELLED |
| SeatAllocation.Status | AVAILABLE, HELD, CONFIRMED, BLOCKED |
| Booking.Status | PENDING, CONFIRMED, EXPIRED, CANCELLED |
| Ticket.Status | VALID, USED, VOID |
| Payment.Method | CARD, CASH (CASH only with RecordedByAccountID) |
| Payment.Status | SUCCEEDED, FAILED |
| PricingRule.DayType | WEEKDAY, WEEKEND (Fri+Sat) |
| AuditLog.ActionType | BOOKING_CANCELLED, SCREENING_CANCELLED, PRICE_CHANGED, PROMOTION_CHANGED, ACCOUNT_DEACTIVATED |
| AuditLog.TargetType | BOOKING, SCREENING, SEAT_CATEGORY, PRICING_RULE, PROMOTION, ACCOUNT |

### Rules the database must enforce

- [ ] **One hold per seat:** `UNIQUE (ScreeningID, SeatID)` on SeatAllocation. The hold seats procedure only takes seats that are still AVAILABLE, in one transaction.
- [ ] **One successful payment per booking:** the pay procedure only pays a PENDING booking.
- [ ] **One refund per payment:** `UNIQUE (PaymentID)` on Refund.
- [ ] **Promotion limit:** the pay procedure locks the promotion, counts the paid bookings that used the code and refuses it once the limit is reached.
- [ ] **Roles on links:** a trigger on each table that links to an account checks the role:
  - Booking.CustomerAccountID → CUSTOMER
  - SoldBy / RecordedBy / ValidatedBy → CLERK
  - AuditLog.ActorAccountID → CLERK or ADMIN
  - CreatedBy → ADMIN
- [ ] **Audit:** insert the AuditLog row in the same transaction as the action. The `trg_AuditLog_NoChanges` trigger blocks every UPDATE and DELETE on AuditLog.

### Business rules to code

- [ ] **Money equalities** (check when paying/refunding): `Booking.TotalAmount = SUM(Ticket.ChargedPrice) = successful Payment.Amount`, and `Refund.Amount = Payment.Amount`.
- [ ] **Admission:** validate from `StartsAt - 30 min` until `EndsAt`. The ticket must be VALID, the booking CONFIRMED, and the screening SCHEDULED.
- [ ] **Cancellation:** only before `StartsAt` and only if no ticket of the booking is USED. An admin cancelling a screening refunds everything, including used tickets.
- [ ] **Damaged seat:** setting `IsUsable = 0` turns AVAILABLE allocations of future scheduled screenings into BLOCKED. Seats already held or sold stay as they are. Repair turns BLOCKED back into AVAILABLE. New screenings create allocations of unusable seats as BLOCKED.
- [ ] **Price changes:** allowed any time and audited. Sold tickets keep the prices saved on them; an unpaid booking is priced again when it is paid.

---

## Team split

How the implementation is divided between the 4 members. Every member gets an equal share of the database work, since this is a database project, and each member builds their own features end to end: the SQL, the `Controller` functions and the forms.

Stack: **SQL Server** + one **C# WinForms** app, structured like the labs: Form → `Controller.cs` → `DBManager.cs` → SQL Server. Parameterized SQL and small stored procedures, no ORM.
The full feature list is in [Requirements](#requirements). Tables are in [Relational schema](#relational-schema).

### Who does what

| | Member 1 | Member 2 | Member 3 | Member 4 |
|---|---|---|---|---|
| **Main procedure** | Pricing views (matching price rules, price of each seat), used by pay and the booking screens | Pay (tickets with saved prices, promo limit, totals) | Cancel booking (refund, void tickets, free seats, audit); hold seats (10-minute hold, all seats or none) | Create screening (overlap check, seats for the screening) |
| **Second big part** | 7 report queries (statistical, detailed, managerial) | Triggers: role checks on every account link, audit log can't be edited | Tables script (all tables with keys and constraints) | Cancel screening procedure (refund everyone, block seats, audit) |
| **Medium part** | Promo check at checkout (valid code, show the discount before paying) | Release expired holds procedure, ticket validation | Screen views (schedule, seat map, booking and ticket details) | Admin setup with audit rows (movies, halls, seats, pricing rules, promotions) |
| **Small part** | Audit trail search | Accounts (sign up, login, change password, staff accounts, deactivate) | My bookings, find booking | Damaged/repaired seats, promo usage |
| **Forms** | Customer booking (browse, screenings, seat map, timer, promo), reports with charts, audit trail | Login, sign up, change password, payment, staff accounts, validate ticket | Main menus per role, my bookings, find booking, cancel booking, counter sale (find screenings, seat map, registered or walk-in customer, promo) | Admin setup forms (movies, halls, seats, screenings, pricing rules, promotions), cancel screening |

### Shared pieces

- **Project setup:** the repo already has the Visual Studio solution (lab-style `DBManager.cs` with parameters, `Controller.cs`, the `CurrentUser` class, a login form to start from). **Member 3 goes first** with the tables script and the main menu form per role. Everyone builds on these.
- **Seat map:** Member 3 built it as one reusable control, `SeatMapControl` (a button per seat, colored by status), for the counter sale. The customer booking form reuses it.
- **Seed data:** at least 20 rows in the major tables. Everyone adds rows for the tables their features use. Only the first admin is inserted by hand.
- **Schema report (5%):** Member 3 draws the schema diagram (tables, PKs, FK arrows). Everyone adds the constraints, procedures and triggers they wrote.
- **Demo:** each member demos their own features. Everyone writes their own role description for the final delivery.

### Rules for working together

- **One table script.** Member 3 owns it; anyone who needs a table or column change asks Member 3, so there is one version.
- **Lab style:** one `Controller` function per feature, SQL with `@parameters` (never string joining), small procedures where several steps must all happen or none, and audit rows written in the same transaction as the change.
- **Forms:** names in ComboBoxes, never typed IDs; menus by task, not by table; check input before calling the Controller.
- **Git:** one GitHub repo; everyone pulls, then commits and pushes straight to `main`.

---

## TA feedback on the ER report

Received after submitting [phase2-er-report-submitted.pdf](references/phase2-er-report-submitted.pdf).
The TA asked for these fixes in the **corrected ER diagram inside the Database Schema Report**. They will also be checked in the final delivery.

| # | TA point (summary) | How we addressed it | Where |
|---|---|---|---|
| 1 | GENRE was an entity in the approved proposal: justify the change or keep it, so search and filtering stay consistent. | GENRE entity restored (M:N with MOVIE). | ER §4, schema `Genre`, `MovieGenre` |
| 2 | Record, or say you don't track, who sold a counter booking, recorded its payment, validated a ticket, and created staff accounts. | Tracked: SOLD_BY, RECORDED_BY, VALIDATED_BY, CREATED_BY. | ER §5 Traceability |
| 3 | TargetType + TargetReference can't be an FK: explain the validation, and add what changed. | App validates the target in the same transaction; OldValue / NewValue added. | ER §6.10 |
| 4 | Show on the diagram which account roles each relationship accepts. | Role printed in [brackets] in each diamond. | ER overview diagram |
| 5 | List the allowed values of statuses, method, format, age rating and day type in one place. | "Allowed values" table. | ER §4 |
| 6 | Define when admission starts and how it interacts with cancellation. | Opens 30 min before start; no cancellation once a ticket is used. | ER §6.8 |
| 7 | Damaged/repaired seats vs future allocations; money equalities; is EndsAt stored on purpose? | All three stated. | ER §6.7, §6.9 |
| 8 | Can a booked screening's base price or a surcharge change? How is an old ticket's breakdown kept? | Prices may change; tickets store BasePriceAtSale and SurchargeAtSale. | ER §6.6 |
| 9 | One hold per seat, one successful payment per booking, one refund per payment, promotion limits and audited actions will be checked in the final delivery. | Listed as DB constraints to implement. | [Implementation checklist](#implementation-checklist) |

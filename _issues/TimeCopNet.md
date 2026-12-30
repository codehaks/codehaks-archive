# TimeCopNet: issues and pull requests

## Issue 1: Add docker support

open, opened by codehaks on 2022-12-10

Add docker file and docker setup for Linux

## Issue 2: Staff feature

open, opened by codehaks on 2022-12-10

- [x] Staff Database Model
- [x] Index
- [ ] Create
- [ ] Edit
- [ ] Details
- [ ] Staff to User

## Issue 3: Admin link NavBar

closed, opened by codehaks on 2022-12-10

## Issue 4: favicon

closed, opened by codehaks on 2022-12-10

setup favicon 

## Issue 5: Add serilog

closed, opened by codehaks on 2022-12-10

## Issue 6: Client Side Validation

closed, opened by codehaks on 2022-12-12

Add validation with JS

## Issue 7: Bank Holidays Fluent Validation

open, opened by codehaks on 2022-12-14

Add Fluent Validation to Bank Holidays

## Issue 8: Operation 

open, opened by codehaks on 2022-12-15

Send operation result to UI

## Issue 9: Hours

open, opened by codehaks on 2022-12-16

Hours data

## Issue 10: Work Domain

open, opened by codehaks on 2022-12-16

Start Hour and End Hour

## Issue 11: Session Start and end

open, opened by codehaks on 2022-12-30

```sql
SELECT "Id", "StaffName", "StaffId", "LogTime", "Status", "Note", "ModifiedBy", "ModifyState", "ModifyReason", "ModifiedTo", "ModifiedFrom"
	FROM public."Hours"
    WHERE "StaffId"='3219'
    --WHERE "LogTime">'2022-01-01'
    ORDER BY "LogTime" DESC
    LIMIT 10
```

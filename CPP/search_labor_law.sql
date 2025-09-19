-- Search for 'Labor Law Center' or 'LaborLawCenter' across all tables
-- This will search through all text columns in the database

PRINT 'Searching for Labor Law Center or LaborLawCenter across all tables...'
PRINT '=================================================================='

-- Customer table
PRINT 'Searching Customer table...'
SELECT 'Customer' as TableName, CustomerId, Name, Memo, Notes, SalesRep 
FROM Customer 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Memo LIKE '%Labor Law Center%' OR Memo LIKE '%LaborLawCenter%'
   OR Notes LIKE '%Labor Law Center%' OR Notes LIKE '%LaborLawCenter%'
   OR SalesRep LIKE '%Labor Law Center%' OR SalesRep LIKE '%LaborLawCenter%'
   OR BillToEmail LIKE '%Labor Law Center%' OR BillToEmail LIKE '%LaborLawCenter%'
   OR EmployeePDFEmail LIKE '%Labor Law Center%' OR EmployeePDFEmail LIKE '%LaborLawCenter%'

-- Customer.Login table  
PRINT 'Searching Customer.Login table...'
SELECT 'Customer.Login' as TableName, CustomerId, Name, Email 
FROM [Customer.Login] 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Email LIKE '%Labor Law Center%' OR Email LIKE '%LaborLawCenter%'

-- Location table
PRINT 'Searching Location table...'
SELECT 'Location' as TableName, LocationId, CustomerId, Name, Address1, Address2, City, State, Attention, Phone 
FROM Location 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- FulfillmentOrder table
PRINT 'Searching FulfillmentOrder table...'
SELECT 'FulfillmentOrder' as TableName, FulfillmentOrderId, CustomerId, Name, Address1, Address2, City, State, Attention 
FROM FulfillmentOrder 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- ShippedOrder table
PRINT 'Searching ShippedOrder table...'
SELECT 'ShippedOrder' as TableName, ShippedOrderId, CustomerId, Name, Address1, Address2, City, State, Attention 
FROM ShippedOrder 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- MultiOrder.Order table
PRINT 'Searching MultiOrder.Order table...'
SELECT 'MultiOrder.Order' as TableName, MultiOrderId, Name, Email, Phone, SalesRep 
FROM [MultiOrder.Order] 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Email LIKE '%Labor Law Center%' OR Email LIKE '%LaborLawCenter%'
   OR SalesRep LIKE '%Labor Law Center%' OR SalesRep LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- MultiOrder.Location table
PRINT 'Searching MultiOrder.Location table...'
SELECT 'MultiOrder.Location' as TableName, MultiOrderId, LocationId, Name, Address1, Address2, City, State, Attention 
FROM [MultiOrder.Location] 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'

-- ReplacementOrder table
PRINT 'Searching ReplacementOrder table...'
SELECT 'ReplacementOrder' as TableName, ReplacementOrderId, CustomerId, Name, Address1, Address2, City, State, Attention 
FROM ReplacementOrder 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- Reshipment table
PRINT 'Searching Reshipment table...'
SELECT 'Reshipment' as TableName, ReshipmentId, CustomerId, Name, Address1, Address2, City, State, Attention 
FROM Reshipment 
WHERE Name LIKE '%Labor Law Center%' OR Name LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'
   OR SpecialInstructions LIKE '%Labor Law Center%' OR SpecialInstructions LIKE '%LaborLawCenter%'

-- Return table
PRINT 'Searching Return table...'
SELECT 'Return' as TableName, ReturnId, Company, Email, Address1, Address2, City, State, Attention 
FROM [Return] 
WHERE Company LIKE '%Labor Law Center%' OR Company LIKE '%LaborLawCenter%'
   OR Email LIKE '%Labor Law Center%' OR Email LIKE '%LaborLawCenter%'
   OR Address1 LIKE '%Labor Law Center%' OR Address1 LIKE '%LaborLawCenter%'
   OR Address2 LIKE '%Labor Law Center%' OR Address2 LIKE '%LaborLawCenter%'
   OR Attention LIKE '%Labor Law Center%' OR Attention LIKE '%LaborLawCenter%'

-- EmailLog table
PRINT 'Searching EmailLog table...'
SELECT 'EmailLog' as TableName, EmailLogId, Recipient, Sender, Subject, LEFT(Body, 100) as BodyPreview 
FROM EmailLog 
WHERE Recipient LIKE '%Labor Law Center%' OR Recipient LIKE '%LaborLawCenter%'
   OR Sender LIKE '%Labor Law Center%' OR Sender LIKE '%LaborLawCenter%'
   OR Subject LIKE '%Labor Law Center%' OR Subject LIKE '%LaborLawCenter%'
   OR Body LIKE '%Labor Law Center%' OR Body LIKE '%LaborLawCenter%'

PRINT 'Search complete!'

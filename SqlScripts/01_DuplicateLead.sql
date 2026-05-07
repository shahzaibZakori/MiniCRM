--Find leads sharing same email 
SELECT Email, Phone, Count(*) AS Duplicate_Count,
       STRING_AGG(CAST(Id as NVARCHAR), ', ') AS LeadsId
       From Leads 
       GROUP BY Email, Phone
       HAVING COUNT(*) > 1;
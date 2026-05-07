--Percentage of leads converted in last 30 days
SELECT COUNT(*) AS TotalLeads,  
       SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END) AS ConvertedLeads,
       CAST(
            SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END) * 100.0 / NULLIF(COUNT(*), 0) 
            AS DECIMAL(5,2)
       ) AS ConversionRatePercent
    FROM Leads
    WHERE CreatedAt >= DATEADD(DAY, -30, GETUTCDATE());
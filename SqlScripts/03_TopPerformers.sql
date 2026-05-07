--TOP 5 performers by conversions

SELECT TOP 5 
          ChangedBy AS UserName,
          COUNT(LeadId) AS Conversions,
          MAX(ChangedAt) AS LastConversionDate
FROM LeadStatusHistories
WHERE ToStatus = 2
GROUP BY ChangedBy
ORDER BY Conversions DESC;
       
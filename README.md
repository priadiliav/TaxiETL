### Intro

For the data import, i used SqlBulkCopy over the any ORM's or Micro ORM's, since this is a one-time bulk load (not crud), gives a performance boost due to direct bulk insert protocol to sql server

Csv reading and writing is fully streaming, so it can handle large files without blowing up memory.

Duplicates are detected using HashSet, o(1) lookups by the composite key. For larger datasets, this could be moved to the database layer with temp tables.

Import result for the default input file: 
```bash
Import completed:
- Total rows in database: 29889
- Duplicates removed: 111
- Duplicates written to: duplicates.csv
- Duration: 1.13 seconds
```

### Run
1) Start SQL Server with Docker
```bash
docker-compose up -d
```
2) Define source and duplicate file's pathes in appsetings.json
```json
"Settings": {
  "SourceFilePath": "source.csv",
  "DuplicatesFilePath": "duplicates.csv",
  "BatchSize": 10000
}
```
3) Run etl
```bash
cd src/TaxiETL.Cli
dotnet run
```

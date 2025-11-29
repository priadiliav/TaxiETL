/opt/mssql/bin/sqlservr &

echo "waiting for sql"
for i in {1..60}; do
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SELECT 1" > /dev/null 2>&1
    if [ $? -eq 0 ]; then
        echo "sql is up"
        break
    fi
    echo "waiting... ($i/60)"
    sleep 1
done

echo "running database seed script..."
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /scripts/init.sql

echo "database seed complete!"

wait

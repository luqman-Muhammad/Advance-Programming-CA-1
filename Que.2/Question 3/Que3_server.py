import socket
import sqlite3
import random
import hashlib

# Create database
conn = sqlite3.connect('dbs_admissions.db')
cursor = conn.cursor()
cursor.execute('''
    CREATE TABLE IF NOT EXISTS applications (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        app_number TEXT UNIQUE,
        name TEXT,
        address TEXT,
        qualifications TEXT,
        course TEXT,
        start_year TEXT,
        start_month TEXT
    )
''')
conn.commit()
conn.close()

print("="*50)
print("DBS ADMISSION SERVER")
print("Database: SQLite (dbs_admissions.db)")
print("Protocol: TCP (Connection-Oriented)")
print("Security: Data validation enabled")
print("="*50)
print("Server started on localhost:5000")
print("Waiting for clients...\n")

# Start server with TCP
server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(('localhost', 5000))
server.listen(5)

while True:
    client, address = server.accept()
    print(f"Connection from: {address}")
    
    # Receive data
    data = client.recv(1024).decode()
    
    # Security: Validate data format
    parts = data.split("|")
    if len(parts) != 6:
        client.send("ERROR".encode())
        client.close()
        print("Invalid data format!")
        continue
    
    # Security: Check for empty fields
    if any(part.strip() == "" for part in parts):
        client.send("ERROR".encode())
        client.close()
        print("Empty fields detected!")
        continue
    
    print("Received application data:")
    print(f"  Name: {parts[0]}")
    print(f"  Address: {parts[1]}")
    print(f"  Qualifications: {parts[2]}")
    print(f"  Course: {parts[3]}")
    print(f"  Start: {parts[5]} {parts[4]}")
    
    # Generate unique application number
    app_number = "DBS" + str(random.randint(10000, 99999))
    
    # Save to database
    conn = sqlite3.connect('dbs_admissions.db')
    cursor = conn.cursor()
    cursor.execute('''
        INSERT INTO applications 
        (app_number, name, address, qualifications, course, start_year, start_month)
        VALUES (?, ?, ?, ?, ?, ?, ?)
    ''', (app_number, parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]))
    conn.commit()
    conn.close()
    
    print(f"Application Number Generated: {app_number}")
    print("Saved to database!\n")
    
    # Send application number back to client
    client.send(app_number.encode())
    client.close()
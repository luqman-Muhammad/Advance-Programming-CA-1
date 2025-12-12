import requests
from bs4 import BeautifulSoup
import csv

# Step 1: Get webpage
url = "https://booking-hotels2.tiiny.site/"
response = requests.get(url)
soup = BeautifulSoup(response.text, "html.parser")

# Step 2: Extract hotel data
rooms = []
for hotel in soup.find_all("div", class_="hotel-card"):
    name = hotel.find("div", class_="hotel-name").get_text(strip=True)
    room_type = hotel.find("div", class_="hotel-description").get_text(strip=True)
    price = hotel.find("div", class_="current-pricsne").get_text(strip=True)
    period = hotel.find("div", class_="nights-info").get_text(strip=True)

    rooms.append([name, room_type, price, period])

    # Stop after 10 rooms
    if len(rooms) >= 10:
        break

# Step 3: Save to CSV
filename = "hotel_prices.csv"
with open(filename, "w", newline="", encoding="utf-8") as f:
    writer = csv.writer(f)
    writer.writerow(["Hotel Name", "Room Type", "Price", "Period"])
    writer.writerows(rooms)

# Step 4: Read back and display
with open(filename, "r", encoding="utf-8") as f:
    reader = csv.reader(f)
    for row in reader:
        print(row)

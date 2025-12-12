import socket

print("="*50)
print("DBS ADMISSION APPLICATION SYSTEM")
print("Protocol: TCP (Connection-Oriented)")
print("="*50)

# Get applicant information
print("\nPlease enter your details:\n")

name = input("Full Name: ").strip()
address = input("Address: ").strip()
qualifications = input("Educational Qualifications: ").strip()

print("\nAvailable Courses:")
print("1. MSc in Cyber Security")
print("2. MSc Information Systems & Computing")
print("3. MSc Data Analytics")

course_choice = input("\nSelect course (1/2/3): ").strip()

courses = {
    "1": "MSc in Cyber Security",
    "2": "MSc Information Systems & Computing",
    "3": "MSc Data Analytics"
}
course = courses.get(course_choice, "MSc in Cyber Security")

start_year = input("Intended Start Year (e.g., 2025): ").strip()
start_month = input("Intended Start Month (e.g., September): ").strip()

# Security: Validate input before sending
if not name or not address or not qualifications or not start_year or not start_month:
    print("\nERROR: All fields are required!")
    exit()

# Prepare data (using | as delimiter)
data = f"{name}|{address}|{qualifications}|{course}|{start_year}|{start_month}"

# Connect to server using TCP
print("\nConnecting to DBS server...")

try:
    client = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    client.connect(('localhost', 5000))
    
    print("Connected successfully!")
    print("Sending application data...")
    
    # Send data to server
    client.send(data.encode())
    
    # Receive application number from server
    response = client.recv(1024).decode()
    
    if response == "ERROR":
        print("\nERROR: Application rejected by server!")
    else:
        print("\n" + "="*50)
        print("APPLICATION SUBMITTED SUCCESSFULLY!")
        print("="*50)
        print(f"Your Application Number: {response}")
        print("\nPlease save this number for future reference.")
        print("You will receive further communication from DBS.")
        print("="*50)
    
    client.close()

except ConnectionRefusedError:
    print("\nERROR: Cannot connect to server!")
    print("Please make sure the server is running.")
except Exception as e:
    print(f"\nERROR: {e}")
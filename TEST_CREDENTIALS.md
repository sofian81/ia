# EventHub - Test User Credentials

## Database Seeded Users

After running the application, the database will be automatically seeded with the following 5 test users:

### User Credentials Table

| No. | Full Name | Email | Password | Role | Status | Purpose |
|-----|-----------|-------|----------|------|--------|---------|
| 1 | Ahmed Admin | admin@eventhub.com | Admin@123456 | Admin | Approved | Platform administration, user approvals |
| 2 | Fatima Organizer | fatima.organizer@eventhub.com | Organizer@123 | Event Organizer | Approved | Create and manage events |
| 3 | Mohamed EventPlanner | mohamed.planner@eventhub.com | Planner@12345 | Event Organizer | Approved | Create and manage events |
| 4 | Sara Guest | sara.guest@eventhub.com | Guest@123456 | Participant | Approved | Purchase tickets, write reviews |
| 5 | Karim Attendee | karim.attendee@eventhub.com | Attendee@1234 | Participant | Approved | Purchase tickets, write reviews |

---

## User Role Descriptions

### Admin Role (`Admin@eventhub.com`)
- **User**: Ahmed Admin
- **Password**: `Admin@123456`
- **Permissions**:
  - View all users and their registration history
  - Approve/Reject event organizer registration requests
  - Approve/Reject event listings
  - Delete inappropriate reviews
  - View platform dashboard statistics
  - Manage all platform settings

### Event Organizer Role (2 Users)

#### Organizer 1: Fatima Organizer
- **Email**: `fatima.organizer@eventhub.com`
- **Password**: `Organizer@123`
- **Permissions**:
  - Create and manage events
  - View event analytics and ticket sales
  - Manage ticket availability
  - View participant list
  - Receive notifications about ticket purchases

#### Organizer 2: Mohamed EventPlanner
- **Email**: `mohamed.planner@eventhub.com`
- **Password**: `Planner@12345`
- **Permissions**:
  - Same as Organizer 1
  - Pre-approved status (no admin approval needed)

### Participant Role (2 Users)

#### Participant 1: Sara Guest
- **Email**: `sara.guest@eventhub.com`
- **Password**: `Guest@123456`
- **Permissions**:
  - Browse and search events
  - Purchase event tickets
  - View purchased tickets and QR codes
  - Write and submit reviews
  - Favorite events
  - View order history

#### Participant 2: Karim Attendee
- **Email**: `karim.attendee@eventhub.com`
- **Password**: `Attendee@1234`
- **Permissions**:
  - Same as Participant 1

---

## Pre-Seeded Data Summary

### Events (5 Total)
1. **Web Development Summit 2026** - Technology
   - Organizer: Fatima Organizer
   - Date: 30 days from now
   - Price: EGP 500 | Capacity: 100 tickets | Available: 95
   - Status: ✅ Approved

2. **Jazz Night Live** - Music
   - Organizer: Fatima Organizer
   - Date: 15 days from now
   - Price: EGP 150 | Capacity: 200 tickets | Available: 180
   - Status: ✅ Approved

3. **Football Championship Finals** - Sports
   - Organizer: Mohamed EventPlanner
   - Date: 45 days from now
   - Price: EGP 75 | Capacity: 500 tickets | Available: 380
   - Status: ✅ Approved

4. **Business Growth Workshop** - Business
   - Organizer: Mohamed EventPlanner
   - Date: 20 days from now
   - Price: EGP 300 | Capacity: 80 tickets | Available: 60
   - Status: ✅ Approved

5. **Comedy Show Extravaganza** - Entertainment
   - Organizer: Fatima Organizer
   - Date: 25 days from now
   - Price: EGP 200 | Capacity: 150 tickets | Available: 120
   - Status: ✅ Approved

### Tickets (5 Total)
- Participants have already purchased tickets for various events
- All tickets have unique QR codes for check-in
- Ready for QR code scanning and attendance verification

### Orders (5 Total)
- Each participant has completed orders
- All orders marked as completed with transaction records
- Sample data for order history and analytics

### Reviews (5 Total)
- Participants have submitted 5-star, 4-star, and 3-star reviews
- Reviews linked to their event purchases
- Sample data for event ratings and feedback

### Favorites (3 Total)
- Participants have added events to their favorites
- Data available for testing wishlist functionality

---

## Testing Workflows

### Test Admin Approval Flow
1. Log in as **Ahmed Admin** (admin@eventhub.com)
2. Navigate to Admin Dashboard
3. View pending organizer approvals
4. Approve/Reject organizer requests

### Test Event Management
1. Log in as **Fatima Organizer**
2. Create new events or view existing ones
3. Check event analytics dashboard
4. Monitor ticket sales

### Test Ticket Purchase & Reviews
1. Log in as **Sara Guest**
2. Browse events using search
3. Purchase tickets (some already purchased in seed data)
4. Download/scan QR codes
5. Leave reviews for attended events

### Test Admin Dashboard
1. Log in as **Ahmed Admin**
2. View dashboard statistics
3. Check pending events
4. Review user list and organizer status

---

## Important Notes

⚠️ **Security Warning**: These are TEST credentials only. In production:
- Use strong, unique passwords
- Enable password hashing (BCrypt/Argon2)
- Don't commit passwords in code
- Use environment variables for sensitive data
- Implement multi-factor authentication (MFA)

✅ **Database Reset**: To clear seed data and start fresh:
1. Delete the database file or drop the database
2. Restart the application
3. New seed data will be created automatically

🔐 **JWT Token**: After login, a JWT token is returned and stored in localStorage automatically by the frontend.

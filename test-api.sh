#!/bin/bash

# Expense Tracker API Test Script
# This script demonstrates all the API endpoints

BASE_URL="http://localhost:5556/api"

echo "================================"
echo "Expense Tracker API Test Script"
echo "================================"
echo ""

# 1. Sign Up
echo "1. Creating a new user..."
SIGNUP_RESPONSE=$(curl -s -X POST "$BASE_URL/auth/signup" \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "email": "test@example.com",
    "password": "Test123456"
  }')

echo "$SIGNUP_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$SIGNUP_RESPONSE"
TOKEN=$(echo "$SIGNUP_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin)['token'])" 2>/dev/null)
echo ""

# 2. Log In
echo "2. Logging in with existing user..."
LOGIN_RESPONSE=$(curl -s -X POST "$BASE_URL/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "usernameOrEmail": "testuser",
    "password": "Test123456"
  }')

echo "$LOGIN_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$LOGIN_RESPONSE"
TOKEN=$(echo "$LOGIN_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin)['token'])" 2>/dev/null)
echo ""
echo "Token: $TOKEN"
echo ""

# 3. Create Expenses
echo "3. Creating expenses..."
EXPENSE1=$(curl -s -X POST "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Weekly groceries",
    "amount": 125.50,
    "category": "Groceries",
    "date": "2025-12-03T10:00:00Z"
  }')

echo "Expense 1:"
echo "$EXPENSE1" | python3 -m json.tool 2>/dev/null || echo "$EXPENSE1"
EXPENSE1_ID=$(echo "$EXPENSE1" | python3 -c "import sys, json; print(json.load(sys.stdin)['id'])" 2>/dev/null)
echo ""

EXPENSE2=$(curl -s -X POST "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Coffee at Starbucks",
    "amount": 4.50,
    "category": "Leisure",
    "date": "2025-12-02T08:30:00Z"
  }')

echo "Expense 2:"
echo "$EXPENSE2" | python3 -m json.tool 2>/dev/null || echo "$EXPENSE2"
echo ""

EXPENSE3=$(curl -s -X POST "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Wireless headphones",
    "amount": 79.99,
    "category": "Electronics",
    "date": "2025-11-25T14:00:00Z"
  }')

echo "Expense 3:"
echo "$EXPENSE3" | python3 -m json.tool 2>/dev/null || echo "$EXPENSE3"
echo ""

# 4. Get All Expenses
echo "4. Getting all expenses..."
ALL_EXPENSES=$(curl -s -X GET "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN")

echo "$ALL_EXPENSES" | python3 -m json.tool 2>/dev/null || echo "$ALL_EXPENSES"
echo ""

# 5. Filter Expenses (Past Week)
echo "5. Filtering expenses (Past Week)..."
FILTERED_EXPENSES=$(curl -s -X GET "$BASE_URL/expenses?filter=PastWeek" \
  -H "Authorization: Bearer $TOKEN")

echo "$FILTERED_EXPENSES" | python3 -m json.tool 2>/dev/null || echo "$FILTERED_EXPENSES"
echo ""

# 6. Get Single Expense
echo "6. Getting single expense (ID: $EXPENSE1_ID)..."
SINGLE_EXPENSE=$(curl -s -X GET "$BASE_URL/expenses/$EXPENSE1_ID" \
  -H "Authorization: Bearer $TOKEN")

echo "$SINGLE_EXPENSE" | python3 -m json.tool 2>/dev/null || echo "$SINGLE_EXPENSE"
echo ""

# 7. Update Expense
echo "7. Updating expense (ID: $EXPENSE1_ID)..."
UPDATED_EXPENSE=$(curl -s -X PUT "$BASE_URL/expenses/$EXPENSE1_ID" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Weekly groceries - Updated",
    "amount": 135.75
  }')

echo "$UPDATED_EXPENSE" | python3 -m json.tool 2>/dev/null || echo "$UPDATED_EXPENSE"
echo ""

# 8. Get All Expenses Again
echo "8. Getting all expenses after update..."
ALL_EXPENSES_UPDATED=$(curl -s -X GET "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN")

echo "$ALL_EXPENSES_UPDATED" | python3 -m json.tool 2>/dev/null || echo "$ALL_EXPENSES_UPDATED"
echo ""

# 9. Delete Expense
echo "9. Deleting expense (ID: $EXPENSE1_ID)..."
DELETE_RESPONSE=$(curl -s -w "\nHTTP Status: %{http_code}" -X DELETE "$BASE_URL/expenses/$EXPENSE1_ID" \
  -H "Authorization: Bearer $TOKEN")

echo "$DELETE_RESPONSE"
echo ""

# 10. Get All Expenses After Delete
echo "10. Getting all expenses after deletion..."
FINAL_EXPENSES=$(curl -s -X GET "$BASE_URL/expenses" \
  -H "Authorization: Bearer $TOKEN")

echo "$FINAL_EXPENSES" | python3 -m json.tool 2>/dev/null || echo "$FINAL_EXPENSES"
echo ""

echo "================================"
echo "Test completed successfully!"
echo "================================"

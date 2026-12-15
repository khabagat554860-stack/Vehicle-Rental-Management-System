# Data Structures and Algorithms Documentation

## 1. Project Focus

This Vehicle Rental Management System demonstrates data structures and algorithms in a Windows Forms application by using in-memory collections, search and sort procedures, pagination, filtering, joins, recursion, and collection-based lookups.

The database stores persistent records through Entity Framework 6, while C# collections and algorithms organize, search, sort, and display those records.

## 2. Data Structures Used

| Data Structure | Implementation | Purpose | Location |
|---|---|---|---|
| `List<T>` | Vehicle, customer, rental, and payment records | Store and process database query results | [VehicleService.cs](./VehicleRentalSystemFinal/Services/VehicleService.cs) and the other service classes |
| `Dictionary<TKey, TValue>` | Integer ID mapped to an entity | Demonstrate key-based lookup | [VehicleService.cs](./VehicleRentalSystemFinal/Services/VehicleService.cs), [CustomerService.cs](./VehicleRentalSystemFinal/Services/CustomerService.cs), [PaymentService.cs](./VehicleRentalSystemFinal/Services/PaymentService.cs), [AdminService.cs](./VehicleRentalSystemFinal/Services/AdminService.cs) |
| `Stack<T>` | Recent payment operation messages | Keep the latest operation on top using LIFO | [PaymentService.cs](./VehicleRentalSystemFinal/Services/PaymentService.cs#L13) |
| `HashSet<T>` | Unique administrator email addresses | Prevent or quickly detect duplicate values | [AdminService.cs](./VehicleRentalSystemFinal/Services/AdminService.cs#L81) |

### 2.1 List

A `List<T>` is a dynamic array. It provides indexed access and can grow as records are added.

Examples:

- `GetAllVehicles()` converts database records into `List<Vehicle>`.
- `GetAllCustomers()` converts customer records into `List<Customer>`.
- `GetAllPayments()` converts payment records into `List<Payment>`.
- Sorting and filtering operations create or replace a list.

Complexity:

| Operation | Average Complexity |
|---|---|
| Access by index | O(1) |
| Add | O(1), or O(n) during resizing |
| Search by value | O(n) |
| Remove by position or value | O(n) |

### 2.2 Dictionary

Each dictionary in the service layer uses an entity ID as the key and the entity object as the value. For example:

```csharp
Dictionary<int, Vehicle> vehicles =
    db.Vehicles.ToList().ToDictionary(v => v.VehicleId);
```

Dictionary lookup is intended for fast retrieval by ID:

- Constructing it: O(n)
- Lookup by key: O(1) average
- Worst-case lookup: O(n) if key collisions affect an implementation

The project also uses `Find()` in CRUD operations. That is a different lookup path and is handled by Entity Framework.

### 2.3 Stack

The payment service uses a static stack to store operation messages:

```csharp
private static Stack<string> paymentHistory =
    new Stack<string>();
```

Each add, update, and delete operation pushes a message. `Peek()` retrieves the most recent message, and `ToList()` converts the stack for display or testing.

The stack follows **Last-In, First-Out (LIFO)**:

- `Push`: O(1)
- `Pop`: O(1)
- `Peek`: O(1)

The payment history is memory-only. It resets when the application restarts and is not stored in SQL Server.

### 2.4 HashSet

`GetUniqueAdminEmails()` builds a case-insensitive set of administrator email addresses:

- Duplicate emails are removed.
- Lookup and duplicate detection use O(1) average time.
- It returns a set rather than a list, so the order is not guaranteed.

The project also checks duplicate emails directly with LINQ `Any()` during create and update operations.

## 3. Search Algorithms

### 3.1 Linear Search

The vehicle, customer, admin, and payment search methods scan collection records and compare property values with the search keyword.

Vehicle example: [VehicleService.cs](./VehicleRentalSystemFinal/Services/VehicleService.cs#L44)

```csharp
return vehicles.Where(v =>
    (v.Brand != null &&
     v.Brand.IndexOf(keyword,
         StringComparison.OrdinalIgnoreCase) >= 0)
    ||
    (v.PlateNumber != null &&
     v.PlateNumber.IndexOf(keyword,
         StringComparison.OrdinalIgnoreCase) >= 0)
).ToList();
```

The customer control applies the search while the user types: [CustomerControl.cs](./VehicleRentalSystemFinal/CustomerControl.cs#L450).

Although the implementation uses LINQ `Where`, it is logically a linear search because every matching element is evaluated in sequence.

Complexity:

| Case | Complexity |
|---|---|
| All records checked | O(n) |
| Result filtering | O(n) |
| Empty keyword | O(n) for retrieving or otherwise preparing the list, depending on the method path |

### 3.2 Binary Search

The project defines `BinarySearchVehicle(vehicleId)` in [VehicleService.cs](./VehicleRentalSystemFinal/Services/VehicleService.cs#L100). It:

1. Gets all vehicles.
2. Sorts them by `VehicleId`.
3. Sets `left` and `right` pointers.
4. Repeatedly divides the search range by comparing the middle element.
5. Moves the left or right pointer according to the result.

Pseudocode:

```text
sort vehicles by VehicleId
left = 0
right = vehicleCount - 1

while left <= right:
    middle = left + (right - left) / 2

    if vehicles[middle].VehicleId == target:
        return vehicles[middle]

    if vehicles[middle].VehicleId < target:
        left = middle + 1
    else:
        right = middle - 1

return not found
```

Complexity:

| Operation | Complexity |
|---|---|
| Binary search | O(log n) after sorting |
| Sorting before each search | O(n log n) |
| Overall current implementation | O(n log n) |

Binary search requires sorted data. The data is sorted by `VehicleId` in this method. It is implemented but is not currently called by a form or button.

## 4. Sorting Algorithms

### 4.1 Quick Sort

Quick Sort is implemented for vehicle brands in [VehicleService.cs](./VehicleRentalSystemFinal/Services/VehicleService.cs#L125).

The active A-Z vehicle sorting button calls `QuickSortVehiclesByName()`:

- [VehicleControl.cs](./VehicleRentalSystemFinal/VehicleControl.cs#L542)
- [VehiclesControl.cs](./VehicleRentalSystemFinal/VehiclesControl.cs#L302)

Quick Sort process:

1. Choose the last vehicle brand as the pivot.
2. Partition records so values less than or equal to the pivot come first.
3. Swap records until the pivot reaches its final position.
4. Recursively sort the left and right sections.

Pseudocode:

```text
QuickSort(list, low, high):
    if low < high:
        pivotIndex = Partition(list, low, high)
        QuickSort(list, low, pivotIndex - 1)
        QuickSort(list, pivotIndex + 1, high)

Partition(list, low, high):
    pivot = brand of list[high]
    i = low - 1

    for j = low to high - 1:
        if brand[j] <= pivot:
            i = i + 1
            swap list[i] and list[j]

    swap list[i + 1] and list[high]
    return i + 1
```

Complexity:

| Case | Complexity |
|---|---|
| Average | O(n log n) |
| Best | O(n log n) |
| Worst | O(n^2) |
| Space | O(log n) average due to recursion |

The implementation compares brand names with `OrdinalIgnoreCase`, so capitalization does not change alphabetical order.

### 4.2 LINQ Sorting

The project also uses LINQ's `OrderBy` and `OrderByDescending`:

- Customer name ascending and descending: [CustomerService.cs](./VehicleRentalSystemFinal/Services/CustomerService.cs#L62)
- Payment date and amount: [PaymentService.cs](./VehicleRentalSystemFinal/Services/PaymentService.cs#L75)
- Admin name: [AdminService.cs](./VehicleRentalSystemFinal/Services/AdminService.cs#L73)
- Recent dashboard rentals: [MainDashboardForm.cs](./VehicleRentalSystemFinal/MainDashboardForm.cs#L342)
- Vehicle brand descending: [VehicleControl.cs](./VehicleRentalSystemFinal/VehicleControl.cs#L552)

LINQ sorting is convenient and readable. It produces a `List<T>` and normally uses an efficient sorting implementation, generally described as O(n log n) for sorting n records.

## 5. Pagination

Vehicle, customer, and rental grids use pagination.

The sequence is:

```text
totalPages = ceiling(recordCount / pageSize)
startIndex = (currentPage - 1) * pageSize
pageData = records.Skip(startIndex).Take(pageSize)
display pageData in DataGridView
```

Relevant examples:

- [VehicleControl.cs](./VehicleRentalSystemFinal/VehicleControl.cs#L187)
- [CustomerControl.cs](./VehicleRentalSystemFinal/CustomerControl.cs#L188)
- [RentalControl3.cs](./VehicleRentalSystemFinal/RentalControl3.cs#L180)

Why pagination is used:

- The grid does not need to display every record at once.
- Only `PageSize` records are loaded into the current view.
- Previous and next page controls update `_currentPage`.

Typical complexity:

| Operation | Complexity |
|---|---|
| Calculate total pages | O(1) |
| Find one page with `Skip` and `Take` | O(n) for the list traversal in this implementation |
| Display one page | O(PageSize) |

This is UI pagination over an already-loaded list. For very large databases, server-side paging with `Skip` and `Take` at the SQL query level would be more scalable.

## 6. Filtering, Querying, and Joins

### Filtering

LINQ `Where` is used to select subsets of records:

- Available vehicles: [RentalControl3.cs](./VehicleRentalSystemFinal/RentalControl3.cs#L193)
- Active rentals: [MainDashboardForm.cs](./VehicleRentalSystemFinal/MainDashboardForm.cs#L265)
- Search matches across vehicles and customers

Filtering complexity is O(n), where n is the number of input records.

### Join

`GetRentalRecords()` joins three data sets:

- Rentals
- Vehicles
- Customers

The result combines rental, vehicle, and customer values into one display object: [RentalService.cs](./VehicleRentalSystemFinal/Services/RentalService.cs#L103).

This demonstrates the join operation used in relational data processing. Entity Framework translates the LINQ join to a SQL join.

### Code Generation

Vehicle, customer, and rental codes use the most recent ID, add 1, and format a two-digit code:

- `VC01`, `VC02`, ... for vehicles
- `CT01`, `CT02`, ... for customers
- `RT01`, `RT02`, ... for rentals

This uses sorting by ID in descending order, followed by `FirstOrDefault()`. The order is not a core sorting feature of the user interface, but it is another example of sorting to find a boundary value.

## 7. Recursion

Quick Sort uses recursion. The responsive layout helper also uses a recursive control traversal:

- [ResponsiveLayoutHelper.cs](./VehicleRentalSystemFinal/ResponsiveLayoutHelper.cs#L61)

`CaptureControls` and `ApplyScale` visit a parent control and recursively visit its children. This is a depth-first traversal of the Windows Forms control hierarchy.

Complexity:

- Visits each control once: O(c)
- Recursive work for c controls: O(c)

## 8. Which Features Should Be Presented in a Panel Demonstration

Present these features in this order:

1. Open Customer Management and demonstrate live search.
2. Open Vehicle Management and sort by brand A-Z.
3. Explain that the A-Z sort is implemented with Quick Sort.
4. Change to Z-A and explain that LINQ `OrderByDescending` is used.
5. Use the Previous and Next buttons to demonstrate pagination.
6. Open Payment Management and explain the in-memory stack of recent operations.
7. Explain dictionary and hash set implementations in the service layer.
8. Mention binary search as an implemented but currently not button-wired demonstration.

## 9. Suggested Panelist Explanation

> “The project uses Entity Framework for database storage, but it applies data structures and algorithms to records after they are retrieved. Our `List<T>` collections store vehicles, customers, rentals, and payments. Dictionaries provide ID-based key lookup, while `HashSet<string>` stores unique administrator emails and a `Stack<string>` keeps recent payment operations in LIFO order.”

> “For searching, we use linear search through LINQ `Where` and `IndexOf`. This allows case-insensitive matching against names, phone numbers, addresses, brands, plate numbers, payment fields, and admin fields.”

> “For sorting, the vehicle feature uses Quick Sort for the A-Z brand order. The partition function uses the last vehicle brand as the pivot. The Z-A option and several customer, admin, and payment sorting features use LINQ `OrderBy` and `OrderByDescending`.”

> “The vehicle service also includes binary search on sorted vehicle IDs and demonstrates divide-and-conquer in O(log n) time after the list is sorted. It is currently available in the service layer but is not exposed by the user interface.”

> “We also implement pagination using `Skip` and `Take`, limiting the number of records shown in the grid. The rental records combine data from three tables using a LINQ join.”

## 10. Live Demonstration Script

### Step 1: Search

1. Open the customer or vehicle screen.
2. Enter part of a name, plate number, or address.
3. Explain that the service method examines records and compares the search text case-insensitively.
4. State that its complexity is O(n).

### Step 2: Quick Sort

1. Open Vehicle Management.
2. Select “Brand (A-Z).”
3. Click “Sort (DSA).”
4. Identify the pivot, partition, recursive calls, and swaps.
5. State average O(n log n) and worst-case O(n^2).

### Step 3: Pagination

1. Add enough records to create multiple pages.
2. Show the page label.
3. Click Next and Previous.
4. Explain `_currentPage`, `PageSize`, `Skip`, and `Take`.

### Step 4: Stack

1. Perform an add, update, or delete payment operation.
2. Explain that the newest operation is pushed onto the in-memory stack.
3. Explain that `Peek` retrieves the latest operation in O(1).
4. Clarify that the history is not persistent.

### Step 5: Dictionary and HashSet

1. Explain the dictionary methods for retrieving an entity by integer ID.
2. Explain the hash set used to collect unique administrator emails.
3. Distinguish list scanning O(n) from dictionary key lookup O(1) average.

## 11. Important Clarifications for the Panel

- LINQ `Where` and `IndexOf` implement a linear search.
- LINQ `OrderBy` is sorting, but only the A-Z vehicle option demonstrates the project's custom Quick Sort implementation.
- The binary search method is implemented, but not called from the visible user interface.
- `Dictionary` methods are service-level examples and are not the main CRUD lookup path.
- The payment stack is process-memory data and does not persist between application runs.
- Pagination is in-memory in the current UI implementation.
- EF and SQL query execution are database operations, not separate visual data structures.

## 12. Complexity Summary

| Feature | Time Complexity | Space Complexity |
|---|---|---|
| Linear search / filtering | O(n) | O(k) result size |
| Binary search | O(log n) after sorting | O(1) |
| Binary search when sorting first | O(n log n) | O(n) for a sorted list |
| Quick Sort average | O(n log n) | O(log n) average recursion |
| Quick Sort worst | O(n^2) | O(n) recursion in worst case |
| LINQ sorting | O(n log n) typical | O(n) |
| Dictionary lookup | O(1) average | O(n) |
| Hash set lookup | O(1) average | O(n) |
| Stack push, pop, peek | O(1) | O(n) |
| Pagination list page | O(n) traversal with `Skip`; O(PageSize) output | O(PageSize) |
| Join | Depends on EF/database execution plan | O(result size) |
| Recursive UI traversal | O(c) for c controls | O(depth) call stack |

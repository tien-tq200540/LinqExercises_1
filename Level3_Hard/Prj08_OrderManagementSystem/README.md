[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 08. Order Management System

* **Độ khó:** `Hard`
* **Chủ đề:** `GroupJoin` · `SelectMany` · `Aggregation` · `Filtering`

---

## 📝 Bối cảnh
Một hệ thống bán hàng trực tuyến lưu trữ thông tin đơn hàng và chi tiết sản phẩm trong từng đơn. Người quản lý muốn thống kê doanh thu và tình trạng mua hàng.

---

## 📥 Input Format

Có ba danh sách dữ liệu:

### Danh sách `Customer`

| Id | Name |
| :---: | :--- |
| 1 | An |
| 2 | Binh |
| 3 | Cuong |
| 4 | Dung |

### Danh sách `Order`

| Id | CustomerId | Status |
| :---: | :---: | :---: |
| 101 | 1 | Completed |
| 102 | 1 | Completed |
| 103 | 2 | Pending |
| 104 | 3 | Completed |
| 105 | 4 | Cancelled |

### Danh sách `OrderDetail`

| OrderId | ProductName | Price | Quantity |
| :---: | :--- | :---: | :---: |
| 101 | Laptop | 20000000 | 1 |
| 101 | Mouse | 300000 | 2 |
| 102 | Keyboard | 800000 | 1 |
| 102 | Mouse | 300000 | 1 |
| 103 | Monitor | 4500000 | 2 |
| 104 | Laptop | 20000000 | 1 |
| 104 | Headphone | 1200000 | 2 |
| 105 | Keyboard | 800000 | 3 |

---

## 🎯 Yêu cầu
1. Tính tổng tiền của từng đơn hàng.
2. Tính tổng doanh thu của hệ thống, chỉ tính những đơn hàng có trạng thái `Completed`.
3. Tính tổng số tiền mua hàng của từng khách hàng, chỉ tính đơn `Completed`.
4. Tìm khách hàng có tổng chi tiêu cao nhất.
5. Liệt kê các khách hàng chưa từng có đơn hàng `Completed`.
6. Tìm sản phẩm được bán nhiều nhất theo tổng số lượng, chỉ tính đơn `Completed`.

---

## 📤 Output kỳ vọng

**Yêu cầu 1:**

| OrderId | Total |
| :---: | :---: |
| 101 | 20.600.000 |
| 102 | 1.100.000 |
| 103 | 9.000.000 |
| 104 | 22.400.000 |
| 105 | 2.400.000 |

* **Yêu cầu 2:** `44.100.000 đồng`

**Yêu cầu 3:**

| Khách hàng | Tổng chi tiêu |
| :--- | :---: |
| An | 21.700.000 |
| Binh | 0 |
| Cuong | 22.400.000 |
| Dung | 0 |

* **Yêu cầu 4:** `Cuong: 22.400.000 đồng.`
* **Yêu cầu 5:** `Binh, Dung.`
* **Yêu cầu 6:**
  * `Mouse: 3 sản phẩm.`

---

## ⚠️ Constraints
* `Customer.Id` và `Order.Id` không trùng nhau.
* Mỗi `Order` phải thuộc một `Customer` tồn tại.
* Mỗi `OrderDetail` phải thuộc một `Order` tồn tại.
* `Price > 0`, `Quantity > 0`.
* `Status` chỉ nhận một trong ba giá trị: `Completed`, `Pending`, `Cancelled`.
* Khách hàng không có đơn `Completed` vẫn phải xuất hiện trong kết quả yêu cầu 3 với tổng chi tiêu bằng `0`.
* Nếu nhiều sản phẩm có cùng số lượng bán cao nhất, trả về tất cả sản phẩm đồng hạng.

---

[💻 Xem code lời giải tại đây](./Program.cs)

---
### 💻 Source Code
* **Entry point:** [Program.cs](./Program.cs)
* **Models:** [Customer.cs](./Customer.cs) · Thêm vào sau

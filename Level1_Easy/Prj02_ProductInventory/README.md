[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 02. Product Inventory

* **Độ khó:** `Easy`
* **Chủ đề:** `Filtering` · `Aggregation` · `Element operators`

---

## 📝 Bối cảnh
Một cửa hàng có danh sách sản phẩm và muốn thống kê tình trạng hàng hóa trong kho.

---

## 📥 Input Format

Một danh sách `Product` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã sản phẩm |
| `Name` | `string` | Tên sản phẩm |
| `Price` | `decimal` | Giá sản phẩm |
| `Quantity` | `int` | Số lượng tồn kho |

### Dữ liệu mẫu

| Id | Name | Price | Quantity |
| :---: | :--- | :---: | :---: |
| 1 | Laptop | 25000000 | 5 |
| 2 | Mouse | 300000 | 20 |
| 3 | Keyboard | 800000 | 0 |
| 4 | Monitor | 4500000 | 8 |
| 5 | Headphone | 1200000 | 12 |
| 6 | Webcam | 900000 | 3 |

---

## 🎯 Yêu cầu
1. Lấy danh sách sản phẩm còn hàng (`Quantity > 0`).
2. Tìm sản phẩm có giá cao nhất.
3. Tính tổng số lượng sản phẩm hiện có trong kho.
4. Tính giá trung bình của tất cả sản phẩm.
5. Kiểm tra xem có sản phẩm nào hết hàng hay không.
6. Tìm sản phẩm đầu tiên có giá dưới `1.000.000` đồng.

---

## 📤 Output kỳ vọng

| Yêu cầu | Kết quả |
| :---: | :--- |
| **1** | `Laptop, Mouse, Monitor, Headphone, Webcam` |
| **2** | `Laptop – 25.000.000` |
| **3** | `48` |
| **4** | `5.450.000` |
| **5** | `True` |
| **6** | `Mouse` |

---

## ⚠️ Constraints
* `Id` không trùng nhau.
* `Name` không được `null` hoặc rỗng.
* `Price > 0`.
* `Quantity >= 0`.
* Danh sách có ít nhất một sản phẩm.
* Nếu không có sản phẩm thỏa mãn yêu cầu 6, kết quả phải được xử lý an toàn, không gây exception.

---
[💻 Xem code lời giải tại đây](./Program.cs)

[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 05. Product Category Analysis

* **Độ khó:** `Medium`
* **Chủ đề:** `GroupBy` · `Distinct` · `Select` · `Aggregation`

---

## 📝 Bối cảnh
Một cửa hàng bán nhiều loại sản phẩm thuộc các danh mục khác nhau. Bộ phận kinh doanh cần thống kê doanh thu dự kiến theo từng danh mục.

---

## 📥 Input Format

Một danh sách `Product` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã sản phẩm |
| `Name` | `string` | Tên sản phẩm |
| `Category` | `string` | Danh mục |
| `Price` | `decimal` | Giá bán |
| `QuantitySold` | `int` | Số lượng đã bán |

### Dữ liệu mẫu

| Id | Name | Category | Price | QuantitySold |
| :---: | :--- | :---: | :---: | :---: |
| 1 | Laptop | Electronics | 20000000 | 5 |
| 2 | Mouse | Electronics | 300000 | 20 |
| 3 | Shirt | Fashion | 250000 | 30 |
| 4 | Jeans | Fashion | 500000 | 10 |
| 5 | Book | Education | 100000 | 50 |
| 6 | Notebook | Education | 50000 | 100 |
| 7 | Keyboard | Electronics | 800000 | 15 |

---

## 🎯 Yêu cầu
1. Lấy danh sách các danh mục sản phẩm không trùng lặp.
2. Đếm số lượng sản phẩm trong mỗi danh mục.
3. Tính doanh thu của từng sản phẩm (`Price × QuantitySold`).
4. Tính tổng doanh thu của từng danh mục.
5. Tìm sản phẩm có doanh thu cao nhất trong toàn bộ cửa hàng.
6. Sắp xếp danh mục theo tổng doanh thu giảm dần.

---

## 📤 Output kỳ vọng

**Bảng thống kê theo danh mục:**

| Danh mục | Số sản phẩm | Tổng doanh thu |
| :--- | :---: | :---: |
| `Electronics` | 3 | 118.000.000 |
| `Fashion` | 2 | 12.500.000 |
| `Education` | 2 | 10.000.000 |

* **Sản phẩm có doanh thu cao nhất:** `Laptop: 100.000.000 đồng.`
* **Thứ tự danh mục theo doanh thu giảm dần:**
  1. `Electronics`
  2. `Fashion`
  3. `Education`

---

## ⚠️ Constraints
* `Id` không trùng nhau.
* `Category` không được `null` hoặc rỗng.
* `Price > 0`.
* `QuantitySold >= 0`.
* Có ít nhất một sản phẩm.
* Doanh thu được tính bằng `decimal`, không sử dụng `double`.

---
[💻 Xem code lời giải tại đây](./Program.cs)

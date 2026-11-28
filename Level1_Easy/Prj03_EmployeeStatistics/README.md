[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 03. Employee Statistics

* **Độ khó:** `Easy`
* **Chủ đề:** `Filtering` · `Aggregation` · `Quantifiers`

---

## 📝 Bối cảnh
Một công ty muốn thống kê thông tin nhân viên để phục vụ cho việc quản lý nhân sự.

---

## 📥 Input Format

Một danh sách `Employee` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã nhân viên |
| `Name` | `string` | Tên nhân viên |
| `Department` | `string` | Phòng ban |
| `Salary` | `decimal` | Lương hàng tháng |

### Dữ liệu mẫu

| Id | Name | Department | Salary |
| :---: | :--- | :---: | :---: |
| 1 | Nam | IT | 20000000 |
| 2 | Lan | HR | 15000000 |
| 3 | Minh | IT | 25000000 |
| 4 | Hoa | Finance | 18000000 |
| 5 | Tuan | HR | 16000000 |
| 6 | Linh | IT | 22000000 |

---

## 🎯 Yêu cầu
1. Lấy danh sách nhân viên thuộc phòng ban `IT`.
2. Tính tổng quỹ lương của công ty.
3. Tính mức lương cao nhất và thấp nhất.
4. Đếm số lượng nhân viên thuộc phòng ban `HR`.
5. Kiểm tra xem tất cả nhân viên có mức lương lớn hơn `10.000.000` đồng hay không.
6. Kiểm tra xem có nhân viên nào thuộc phòng ban `Marketing` hay không.

---

## 📤 Output kỳ vọng

| Yêu cầu | Kết quả |
| :---: | :--- |
| **1** | `Nam, Minh, Linh` |
| **2** | `116.000.000` |
| **3** | `Max: 25.000.000; Min: 15.000.000` |
| **4** | `2` |
| **5** | `True` |
| **6** | `False` |

---

## ⚠️ Constraints
* `Id` không trùng nhau.
* `Department` không được `null` hoặc rỗng.
* `Salary > 0`.
* Danh sách có ít nhất một nhân viên.

---
[💻 Xem code lời giải tại đây](./Program.cs)

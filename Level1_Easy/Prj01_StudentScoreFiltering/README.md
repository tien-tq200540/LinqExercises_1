[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 01. Student Score Filtering

* **Độ khó:** `Easy`
* **Chủ đề:** `Filtering` · `Projection` · `Sorting`

---

## 📝 Bối cảnh
Một giáo viên quản lý danh sách điểm của sinh viên trong lớp học. Giáo viên muốn tìm kiếm những sinh viên đạt yêu cầu và sắp xếp danh sách theo kết quả học tập.

---

## 📥 Input Format

Một danh sách `Student` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã sinh viên |
| `Name` | `string` | Họ tên |
| `Age` | `int` | Tuổi |
| `Score` | `double` | Điểm trung bình (0–10) |

### Dữ liệu mẫu

| Id | Name | Age | Score |
| :---: | :--- | :---: | :---: |
| 1 | An | 20 | 8.5 |
| 2 | Binh | 21 | 6.5 |
| 3 | Cuong | 19 | 9.2 |
| 4 | Dung | 22 | 4.5 |
| 5 | Giang | 20 | 7.8 |
| 6 | Huy | 21 | 5.0 |

---

## 🎯 Yêu cầu
1. Lấy danh sách sinh viên có điểm từ `7.0` trở lên.
2. Lấy danh sách sinh viên có độ tuổi từ `20` đến `21`.
3. Lấy danh sách **tên** của những sinh viên có điểm dưới `5.0`.
4. Sắp xếp danh sách sinh viên theo điểm giảm dần.
5. Lấy danh sách sinh viên có điểm từ `6.0` đến dưới `8.0`, sắp xếp theo tuổi tăng dần.

---

## 📤 Output kỳ vọng

| Yêu cầu | Kết quả |
| :---: | :--- |
| **1** | `An, Cuong, Giang` |
| **2** | `An, Binh, Giang, Huy` |
| **3** | `Dung` |
| **4** | `Cuong, An, Giang, Binh, Huy, Dung` |
| **5** | `Giang, Binh` |

---

## ⚠️ Constraints
* `Id` không trùng nhau.
* `Name` không được `null` hoặc rỗng.
* `Age` nằm trong khoảng `18–30`.
* `Score` nằm trong khoảng `0–10`.
* Có ít nhất một sinh viên trong danh sách.

---
[💻 Xem code lời giải tại đây](./Program.cs)

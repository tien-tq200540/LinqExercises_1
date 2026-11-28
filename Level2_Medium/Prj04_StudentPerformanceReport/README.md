[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 04. Student Performance Report

* **Độ khó:** `Medium`
* **Chủ đề:** `Grouping` · `Aggregation` · `Sorting` · `Projection`

---

## 📝 Bối cảnh
Một trường đại học muốn tạo báo cáo kết quả học tập theo từng lớp.

---

## 📥 Input Format

Một danh sách `Student` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã sinh viên |
| `Name` | `string` | Họ tên |
| `ClassName` | `string` | Tên lớp |
| `Score` | `double` | Điểm trung bình |

### Dữ liệu mẫu

| Id | Name | ClassName | Score |
| :---: | :--- | :---: | :---: |
| 1 | An | CNTT1 | 8.5 |
| 2 | Binh | CNTT1 | 7.0 |
| 3 | Cuong | CNTT1 | 9.0 |
| 4 | Dung | CNTT2 | 6.5 |
| 5 | Giang | CNTT2 | 8.0 |
| 6 | Huy | CNTT2 | 5.5 |
| 7 | Khanh | CNTT3 | 9.5 |
| 8 | Lan | CNTT3 | 8.5 |

---

## 🎯 Yêu cầu
1. Nhóm sinh viên theo lớp.
2. Tính điểm trung bình của từng lớp.
3. Tìm sinh viên có điểm cao nhất trong từng lớp.
4. Đếm số sinh viên có điểm từ `8.0` trở lên trong từng lớp.
5. Sắp xếp các lớp theo điểm trung bình giảm dần.
6. Lấy danh sách những lớp có điểm trung bình lớn hơn `8.0`.

---

## 📤 Output kỳ vọng

**Bảng thống kê theo lớp:**

| Lớp | Số SV | Điểm TB | Điểm cao nhất | Điểm từ 8.0
| :---: | :---: | :---: | :---: | :---: |
| `CNTT1` | 3 | 8.17 | 9.0 | 2 |
| `CNTT2` | 3 | 6.67 | 8.0 | 1 |
| `CNTT3` | 2 | 9.0 | 9.5 | 2 |

* **Thứ tự lớp theo điểm trung bình giảm dần:**
  1. `CNTT3`
  2. `CNTT1`
  3. `CNTT2`
* **Danh sách lớp có điểm trung bình lớn hơn 8.0:** `CNTT1, CNTT3`.

---

## ⚠️ Constraints
* `Id` không trùng nhau.
* `ClassName` không được `null` hoặc rỗng.
* `Score` nằm trong khoảng `0–10`.
* Mỗi lớp có ít nhất một sinh viên.
* Điểm trung bình hiển thị làm tròn đến 2 chữ số thập phân, nhưng phép tính phải sử dụng giá trị chính xác.

---
[💻 Xem code lời giải tại đây](./Program.cs)

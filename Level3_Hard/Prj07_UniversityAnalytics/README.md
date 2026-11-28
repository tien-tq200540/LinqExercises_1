[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 07. University Analytics

* **Độ khó:** `Hard`
* **Chủ đề:** `GroupBy` · `Join` · `Aggregation` · `Ordering`

---

## 📝 Bối cảnh
Một trường đại học muốn xây dựng hệ thống thống kê kết quả học tập của sinh viên theo từng khoa và từng lớp.

---

## 📥 Input Format

Có ba danh sách dữ liệu:

### Danh sách `Department`

| Id | Name |
| :---: | :--- |
| 1 | Computer Science |
| 2 | Information Systems |
| 3 | Software Engineering |

### Danh sách `Class`

| Id | Name | DepartmentId |
| :---: | :--- | :---: |
| 1 | CS101 | 1 |
| 2 | CS102 | 1 |
| 3 | IS101 | 2 |
| 4 | SE101 | 3 |

### Danh sách `Student`

| Id | Name | ClassId | Score |
| :---: | :--- | :---: | :---: |
| 1 | An | 1 | 8.5 |
| 2 | Binh | 1 | 7.0 |
| 3 | Cuong | 2 | 9.0 |
| 4 | Dung | 2 | 6.5 |
| 5 | Giang | 3 | 8.0 |
| 6 | Huy | 3 | 5.5 |
| 7 | Khanh | 4 | 9.5 |
| 8 | Lan | 4 | 8.5 |

---

## 🎯 Yêu cầu
1. Lấy danh sách sinh viên kèm tên lớp và tên khoa tương ứng.
2. Thống kê số lượng sinh viên của từng khoa.
3. Tính điểm trung bình của từng khoa.
4. Tìm sinh viên có điểm cao nhất trong từng khoa.
5. Tìm khoa có điểm trung bình cao nhất.
6. Liệt kê các khoa có ít nhất 2 sinh viên đạt điểm từ `8.0` trở lên.

---

## 📤 Output kỳ vọng

**Yêu cầu 1:**

| Sinh viên | Lớp | Khoa |
| :--- | :---: | :--- |
| An | CS101 | Computer Science |
| Binh | CS101 | Computer Science |
| Cuong | CS102 | Computer Science |
| Dung | CS102 | Computer Science |
| Giang | IS101 | Information Systems |
| Huy | IS101 | Information Systems |
| Khanh | SE101 | Software Engineering |
| Lan | SE101 | Software Engineering |

**Yêu cầu 2–4:**

| Khoa | Số SV | Điểm TB | Sinh viên điểm cao nhất |
| :--- | :---: | :---: | :--- |
| Computer Science | 4 | 7.75 | `Cuong (9.0)` |
| Information Systems | 2 | 6.75 | `Giang (8.0)` |
| Software Engineering | 2 | 9.0 | `Khanh (9.5)` |

* **Yêu cầu 5:** `Software Engineering`
* **Yêu cầu 6:** `Computer Science, Software Engineering`

---

## ⚠️ Constraints
* Mã `Id` của mỗi loại đối tượng không trùng nhau trong Collection tương ứng.
* Mọi `Class.DepartmentId` đều tồn tại trong `Department`.
* Mọi `Student.ClassId` đều tồn tại trong `Class`.
* Điểm nằm trong khoảng `0–10`.
* Mỗi khoa có ít nhất một lớp và mỗi lớp có ít nhất một sinh viên.
* Khi có nhiều sinh viên cùng đạt điểm cao nhất, cần trả về tất cả sinh viên đồng hạng.

---

[💻 Xem code lời giải tại đây](./Program.cs)

---
### 💻 Source Code
* **Entry point:** [Program.cs](./Program.cs)
* **Models:** [Student.cs](./Student.cs) · Thêm vào sau

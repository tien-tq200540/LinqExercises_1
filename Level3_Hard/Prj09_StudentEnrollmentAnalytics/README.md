[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 09. Student Enrollment Analytics

* **Độ khó:** `Hard`
* **Chủ đề:** `SelectMany` · `GroupBy` · `Join` · `Set Operations` · `Dictionary`

---

## 📝 Bối cảnh
Một trường đại học muốn xây dựng báo cáo tổng hợp tình hình đăng ký môn học của sinh viên.

Đây là bài tập tổng hợp cuối cùng, yêu cầu vận dụng nhiều phương thức LINQ để xử lý các Collection có mối quan hệ với nhau.

---

## 📥 Input Format

Có ba danh sách dữ liệu:

### Danh sách `Student`

| Id | Name | Major |
| :---: | :--- | :---: |
| 1 | An | IT |
| 2 | Binh | IT |
| 3 | Cuong | Business |
| 4 | Dung | Business |
| 5 | Giang | IT |

### Danh sách `Course`

| Id | Name | Credits |
| :---: | :--- | :---: |
| 101 | C# Programming | 3 |
| 102 | Database | 3 |
| 103 | Software Engineering | 4 |
| 104 | Marketing | 2 |

### Danh sách `Enrollment`

| StudentId | CourseId | Score |
| :---: | :---: | :---: |
| 1 | 101 | 8.5 |
| 1 | 102 | 7.0 |
| 2 | 101 | 6.5 |
| 2 | 103 | 8.0 |
| 3 | 104 | 9.0 |
| 3 | 102 | 7.5 |
| 4 | 104 | 5.5 |
| 5 | 101 | 9.5 |
| 5 | 103 | 9.0 |

---

## 🎯 Yêu cầu
1. Tạo danh sách sinh viên kèm danh sách các môn học đã đăng ký.
2. Tính tổng số tín chỉ mà từng sinh viên đã đăng ký.
3. Tính điểm trung bình của từng sinh viên trên các môn học đã đăng ký.
4. Tìm sinh viên có điểm trung bình cao nhất.
5. Thống kê số lượng sinh viên đăng ký từng môn học.
6. Tìm những môn học chưa có sinh viên nào đăng ký.
7. Tìm những sinh viên đăng ký tất cả các môn học có số tín chỉ từ `3` trở lên.
8. Tạo một `Dictionary` với `Key` là `StudentId` và `Value` là điểm trung bình của sinh viên.

---

## 📤 Output kỳ vọng

**Yêu cầu 1:**

| Sinh viên | Các môn học |
| :--- | :--- |
| An | C# Programming, Database |
| Binh | C# Programming, Software Engineering |
| Cuong | Marketing, Database |
| Dung | Marketing |
| Giang | C# Programming, Software Engineering |

**Yêu cầu 2–3:**

| Sinh viên | Tổng tín chỉ | Điểm trung bình |
| :--- | :---: | :---: |
| An | 6 | 7.75 |
| Binh | 7 | 7.25 |
| Cuong | 5 | 8.25 |
| Dung | 2 | 5.50 |
| Giang | 7 | 9.25 |

* **Yêu cầu 4:** `Giang: 9.25.`

**Yêu cầu 5:**

| Môn học | Số sinh viên |
| :--- | :---: |
| C# Programming | 3 |
| Database | 2 |
| Software Engineering | 2 |
| Marketing | 2 |

* **Yêu cầu 6:** `Không có môn học nào.`
* **Yêu cầu 7:** `Không có sinh viên nào.`

**Yêu cầu 8:**

| Key (`StudentId`) | Value (`Điểm TB`) |
| :---: | :---: |
| 1 | 7.75 |
| 2 | 7.25 |
| 3 | 8.25 |
| 4 | 5.50 |
| 5 | 9.25 |

---

## ⚠️ Constraints
* `Id` của `Student` và `Course` không trùng nhau trong Collection tương ứng.
* Mỗi `Enrollment` phải tham chiếu đến `Student` và `Course` tồn tại.
* Một sinh viên không được đăng ký cùng một môn học nhiều lần.
* `Credits > 0`.
* `Score` nằm trong khoảng `0–10`.
* Mọi sinh viên đều có ít nhất một môn học đã đăng ký.
* Không được giả định rằng tất cả các môn học đều có sinh viên đăng ký.
* `Dictionary` không được chứa `Key` trùng lặp.

---

[💻 Xem code lời giải tại đây](./Program.cs)

---
### 💻 Source Code
* **Entry point:** [Program.cs](./Program.cs)
* **Models:** [Student.cs](./Student.cs) · Thêm vào sau

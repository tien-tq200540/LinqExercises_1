[⬅️ Quay lại danh sách bài tập](../../README.md)

# Bài 06. Course Enrollment

* **Độ khó:** `Medium`
* **Chủ đề:** `Set Operations` · `Filtering` · `Transformation`

---

## 📝 Bối cảnh
Một trường đại học có hai danh sách sinh viên đăng ký tham gia hai khóa học khác nhau. Bộ phận đào tạo cần thống kê danh sách sinh viên theo tình trạng đăng ký.

---

## 📥 Input Format

Hai danh sách `Student` với cấu trúc:

| Property | Data type | Mô tả |
| :--- | :---: | :--- |
| `Id` | `int` | Mã sinh viên |
| `Name` | `string` | Tên sinh viên |

### Danh sách khóa học A

| Id | Name |
| :---: | :--- |
| 1 | An |
| 2 | Binh |
| 3 | Cuong |
| 4 | Dung |
| 5 | Giang |

### Danh sách khóa học B

| Id | Name |
| :---: | :--- |
| 3 | Cuong |
| 4 | Dung |
| 5 | Giang |
| 6 | Huy |
| 7 | Khanh |

---

## 🎯 Yêu cầu
1. Tìm danh sách sinh viên đăng ký cả hai khóa học.
2. Tìm danh sách sinh viên chỉ đăng ký khóa học A.
3. Tìm danh sách sinh viên chỉ đăng ký khóa học B.
4. Tìm danh sách sinh viên đăng ký ít nhất một trong hai khóa học.
5. Đếm tổng số sinh viên khác nhau đã đăng ký hai khóa học.

---

## 📤 Output kỳ vọng

| Yêu cầu | Kết quả |
| :---: | :--- |
| **1** | `Cuong, Dung, Giang` |
| **2** | `An, Binh` |
| **3** | `Huy, Khanh` |
| **4** | `An, Binh, Cuong, Dung, Giang, Huy, Khanh` |
| **5** | `7` |

---

## ⚠️ Constraints
* `Id` không trùng trong cùng một danh sách.
* Một sinh viên có thể xuất hiện trong cả hai danh sách.
* Khi so sánh sinh viên, sử dụng `Id` làm tiêu chí xác định danh tính.
* Không được mặc định rằng hai đối tượng `Student` khác nhau trong bộ nhớ sẽ được coi là cùng một sinh viên chỉ vì chúng có cùng `Id`.

---
[💻 Xem code lời giải tại đây](./Program.cs)

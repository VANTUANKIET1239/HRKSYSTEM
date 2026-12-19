# Kiểm kê ảnh kỹ năng và prompt tạo icon

**Cập nhật 19/12/2026:** xem [25 prompt còn lại và kết quả mapping DB](./skill-icons-remaining-prompts.md). Phần dưới giữ nguyên dữ liệu kiểm kê và prompt gốc ngày 31/10/2026 để tham khảo.

Kiểm tra ngày 31/10/2026 bằng SELECT trực tiếp database local HRK, đối chiếu file trong source UI và resolve alias trong [asset-paths.json](../HrkUi/src/assets/catalog/asset-paths.json). Đã xem ảnh nhân vật đang được DB sử dụng. Không cập nhật database, cache hoặc ảnh game.

## Kết quả

Hiệu ứng thi triển trong trận được kiểm kê riêng tại [skill-vfx-audit.md](./skill-vfx-audit.md); tình trạng thiếu icon dưới đây không đồng nghĩa nhân vật chưa có VFX.

Tài liệu có hai prompt độc lập: **tạo icon tĩnh** ở phần đầu và **[refactor hiệu ứng thi triển trong trận, kèm lưu bản cũ để khôi phục](#prompt-refactor-vfx)** ở cuối. Chọn đúng phần theo công việc cần thực hiện.

- 30 nhân vật, 60 liên kết nhân vật–kỹ năng, 53 SkillId khác nhau; tất cả liên kết được liệt kê theo dữ liệu DB hiện tại.
- 21 nhân vật thiếu ảnh ở 42 vị trí: 24 ImagePath trống và 18 ImagePath trỏ tới file không có trong source. Các Icon tương ứng cũng chưa cung cấp một file ảnh thay thế tồn tại.
- 42 vị trí này tương ứng **35 SkillId cần tạo ảnh** vì NORMAL_ATTACK đang dùng chung cho 8 hero: 1, 2, 4, 5, 6, 7, 8, 10.
- 6 nhân vật khác dùng chung ảnh VFX giữa hai kỹ năng: 12 vị trí có file, nhưng chưa có icon riêng biệt.
- Siba Thiên Thần dùng avatar nhân vật cho cả hai kỹ năng: có file nhưng chưa có icon kỹ năng riêng.
- Tao là nhất và Long Lê Con Mèo có đủ 4 icon riêng và file tồn tại.

Các tên như K Cởi Trần, Nam Deadline, Coder Bảnh, Tester Đẹp, PM Hối Hả, QA Kỹ Tính lấy đúng DB hiện tại. Một số tên/mô tả cũ trong migration khác với DB; không đổi tên hoặc suy diễn ngoại hình chỉ từ tên hiển thị.

## Danh sách thiếu ảnh

| ID | Nhân vật | Kỹ năng còn thiếu ảnh | Tình trạng | Tham chiếu |
|---|---|---|---|---|
| 1 | K Cởi Trần | Đánh Thường / Phán Quyết Sấm Sét Cởi Trần | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 1](../HrkUi/src/assets/images/dcs-game/heroes/kiet.png) |
| 2 | Nam Deadline | Đánh Thường / Pháo Quang Phổ Tiệt Trùng | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 2](../HrkUi/src/assets/images/dcs-game/heroes/trg-kiet-covid.png) |
| 3 | Chuẩn Men | Cú Đấm Nam Thần / Ricardo Milos! | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 3](../HrkUi/src/assets/images/dcs-game/heroes/ricardo-milos.png) |
| 4 | Coder Bảnh | Đánh Thường / Kiến Thức Sang Chấn | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 4](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-hs.png) |
| 5 | Tester Đẹp | Đánh Thường / Giáp Hư Không | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 5](../HrkUi/src/assets/images/dcs-game/heroes/nghiaphuc-bongtoi.png) |
| 6 | Tướng Long Quân Đội | Đánh Thường / Oanh Tạc Hàng Sau | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 6](../HrkUi/src/assets/images/dcs-game/heroes/tuonglong-quandoi.png) |
| 7 | PM Hối Hả | Đánh Thường / Đổi Ngôi Đầu Độc | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 7](../HrkUi/src/assets/images/dcs-game/heroes/quangvinh-barber.png) |
| 8 | QA Kỹ Tính | Đánh Thường / Lệnh All-In Hủy Diệt | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 8](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-cobac.png) |
| 9 | Kiet Noel | Hồi Máu Cơ Bản / Quà Tặng Đêm Đông | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 9](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-noel.png) |
| 10 | Hoàng Nguyên | Đánh Thường / Deadlift Địa Chấn | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 10](../HrkUi/src/assets/images/dcs-game/heroes/hoang-nguyen-gymer.png) |
| 12 | Thanh Thái Aura | Quét Cho Có / Lôi Chổi Xích Hồng | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 12](../HrkUi/src/assets/images/dcs-game/heroes/thanh-thai-aura.png) |
| 13 | Nghĩa Phục Prime | Khiên Này Có Bảo Hành / Thành Trì Prime: Không Ai Được Phép Ngã | Chưa khai báo ImagePath | [Ảnh tham chiếu ID 13](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png) |
| 26 | Kiệt Bác Sĩ | Chẩn Mạch Từ Xa / Phác Đồ Cấp Cứu | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 26](../HrkUi/src/assets/images/dcs-game/heroes/kiet-bac-si-epic.png) |
| 27 | Trường Kiệt Chu Mỏ | Hôn Gió Cảnh Cáo / Nụ Hôn Đoạt Hồn | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 27](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-chu-mo-epic.png) |
| 28 | Tiến Dũng Tổng Đài | Ping Cuộc Gọi / Hội Nghị Khẩn Cấp | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 28](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-tong-dai-epic.png) |
| 29 | Quốc Nhân Giả Diện | Vết Cắt Ngụy Trang / Dạ Hành Phân Ảnh | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 29](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-gia-dien-epic.png) |
| 30 | Cậu Vàng Mặt Lạnh | Ngồi Im Phán Xét / Bình Thản Che Chở | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 30](../HrkUi/src/assets/images/dcs-game/heroes/cau-vang-mat-lanh-epic.png) |
| 32 | Kiệt Mái Xéo | Đường Kiếm Mái Xéo / Tam Phong Đoạn Ảnh | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 32](../HrkUi/src/assets/images/dcs-game/heroes/kiet-mai-xeo.jpg) |
| 33 | Trường Kiệt Tốt Nghiệp Cấp 3 | Bảo Vệ Lễ Tốt Nghiệp / Thủ Khoa Đứng Tuyến Đầu | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 33](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png) |
| 34 | Quốc Nhân Tốt Nghiệp Cấp 3 | Nhận Xét Bên Lề / Hội Đồng Phản Biện | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 34](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png) |
| 36 | Quốc Nhân Chạy Ngay Đi | Lửa Nến Xuyên Hàng / Chạy Ngay Đi | Đã khai báo nhưng thiếu file | [Ảnh tham chiếu ID 36](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png) |

## Có ảnh nhưng nên tạo icon riêng ở đợt sau

| ID | Nhân vật | Hai kỹ năng | Tình trạng |
|---|---|---|---|
| 20 | Trọng Chưa Nổ | Rút Chốt Thử Thôi / Ba Giây Chưa Nổ | Dùng ảnh VFX chung |
| 21 | Quang Vinh THCS | Trực Nhật Kiên Cường / Hàng Rào Danh Dự | Dùng ảnh VFX chung |
| 22 | Nguyên Xàm Lớn | Nói Một Là Một / Đại Ca Xuống Sân | Dùng ảnh VFX chung |
| 23 | Tiến Dũng Xuân | Khai Bút Đầu Xuân / Vạn Tự Khai Hoa | Dùng ảnh VFX chung |
| 24 | Văn Trọng Điện Vàng | Tĩnh Điện Má Hồng / Điện Vàng Liên Hoàn | Dùng ảnh VFX chung |
| 25 | Tường Long Cấp 3 | Giao Bài Tận Nơi / Chuông Vào Tiết | Dùng ảnh VFX chung |
| 31 | Siba Thiên Thần | Cánh Nhẹ Cổ Vũ / Thiên Hộ Giáng Thế | Dùng avatar nhân vật |

Nếu chỉ sửa thiếu ảnh: tạo 35 ảnh. Nếu thay cả ảnh VFX/avatar bằng icon riêng cho từng SkillId: thêm 14 ảnh, tổng 49 ảnh mới. Bốn icon hiện có được giữ lại.

## Lưu ý dữ liệu và giao diện

- [HrkSkillTemplate.ImagePath](../Services/HRKGAME/GAME.Domain/Entities/HrkSkillTemplate.cs) lưu ảnh theo SkillId, không theo từng người sử dụng. Vì thế NORMAL_ATTACK chỉ có một ảnh chung trong mô hình hiện tại. Nếu muốn 8 ảnh đánh thường riêng, cần thiết kế ảnh override theo liên kết hero–skill; chưa thực hiện trong phạm vi này.
- Các cặp kỹ năng Epic đang cùng trỏ một filename không tồn tại. Prompt dưới đây tạo ảnh riêng theo SkillId; khi tích hợp sau này cần cập nhật từng ImagePath, không ghi đè hai ảnh khác nhau vào cùng một tên file.
- [Giao diện võ tướng](../HrkUi/src/app/dcs-game/src/app/features/home/components/hero-management/hero-management.component.html) chỉ dùng Bootstrap icon khi ImagePath trống. ImagePath có giá trị nhưng file hỏng không đi vào nhánh fallback đó; đây là lỗi thiếu asset thực sự. Chưa chỉnh code trong lần kiểm kê này.
- Ảnh VFX là tài nguyên trình diễn trận đấu, không thay thế/xóa chúng khi tạo icon kỹ năng.

# Prompt đầy đủ — sao chép từ đây

Bạn là art director và họa sĩ icon kỹ năng cho DCS, game chiến thuật sưu tầm nhân vật có chất fantasy hiện đại, công nghệ và hài hước. Hãy tạo bộ ảnh đại diện kỹ năng đang thiếu dựa trên manifest phía dưới, tên kỹ năng, mô tả gameplay và ảnh tham chiếu của từng nhân vật.

## Phạm vi

1. Đợt bắt buộc tạo đúng 35 ảnh riêng cho 35 SkillId trong manifest. Mỗi ảnh một file; không gộp thành một collage/sprite sheet để bàn giao.
2. Không tạo lại bốn icon đã có của Tao là nhất và Long Lê Con Mèo. Không tạo thêm nhân vật/kỹ năng, không đổi tên hoặc gameplay. Không tạo ảnh thuộc nhóm VFX/avatar dùng tạm ở đợt này.
3. Đọc/xem ảnh tham chiếu trước khi vẽ. Với công cụ không truy cập được repo, yêu cầu đầu vào là các ảnh tham chiếu được đính kèm và gắn đúng HeroId. Không tự thay chân dung khi chưa có ảnh.
4. NORMAL_ATTACK dùng chung cho 8 nhân vật, chỉ tạo một icon tấn công trung tính. Tất cả icon còn lại phải gợi được chủ nhân qua vũ khí, găng tay, mặt nạ, mái tóc, bộ đồ, màu năng lượng hoặc đạo cụ thực tế.

## Phong cách thống nhất

- Fantasy bán hiện thực, painted game icon sắc nét, vật liệu kim loại/vải/ánh sáng có chiều sâu, màu đậm và tương phản rõ. Phù hợp nhân vật hiện có: không đổi thành chibi, pixel art, vector phẳng hay ảnh chụp sản phẩm.
- Bố cục tối đa một chủ thể chính và 1–2 lớp hiệu ứng hỗ trợ. Ưu tiên cận vũ khí, bàn tay, đạo cụ hoặc hành động đặc trưng thay vì chân dung toàn thân nhỏ xíu.
- Chủ thể chiếm khoảng 65–80% khung, nét silhouette rõ, chừa vùng an toàn khoảng 10% để UI crop. Kiểm tra đọc được ở 48×48 và 64×64.
- Dùng cùng hướng ánh sáng và độ chi tiết. Màu mỗi nhân vật bám ảnh gốc; kỹ năng thường đơn giản/gọn hơn kỹ năng nộ. Hai kỹ năng cùng nhân vật khác rõ bố cục và cơ chế, không chỉ đổi màu.
- Nền tối có chiều sâu và chút khói/particle phù hợp, không quá nhiều vật thể hoặc cảnh quan. Nền phủ kín hình vuông; đây là icon UI, không phải sprite cắt nền.
- Không nhúng chữ, tên kỹ năng, số sát thương, phần trăm, watermark, logo hoặc khung trang trí. Không dùng biểu tượng UI làm nội dung thay cho hình vẽ.
- Giữ nhận diện, giới tính/loài, trang phục, màu tóc và vũ khí theo ảnh. Nếu dùng cận mặt thì giữ nét nhận diện, không sáng tạo gương mặt khác. Chó vẫn là chó, không biến thành người đầu chó.
- Không có gore, chi tiết máu me hoặc nội dung gợi dục; với nhân vật không áo chỉ dùng crop thân trên/hành động chiến đấu phù hợp game.

## Quy cách bàn giao

- Mỗi icon master 1024×1024 PNG sRGB, nền tối kín, không có chữ/khung.
- Bản dùng trên web đề xuất 256×256 WebP hoặc PNG theo pipeline hiện tại; giữ bản master. Không ghi một định dạng nhưng đặt đuôi định dạng khác.
- Tên file master theo SkillId viết thường, thay dấu gạch dưới bằng gạch nối: ví dụ normal-attack.png. File gợi ý thuộc images/dcs-game/skills/; các đường dẫn đề xuất dưới đây chưa phải asset tồn tại.
- Cung cấp manifest SkillId → filename → HeroId tham chiếu, contact sheet có tên ở ngoài từng ảnh để duyệt và báo cáo kiểm tra 64×64. Contact sheet chỉ dùng duyệt, không thay thế file riêng.
- Đầu tiên duyệt 3 mẫu khác nhau: Lôi Chổi Xích Hồng, Phác Đồ Cấp Cứu và Bình Thản Che Chở. Sau khi thống nhất style mới triển khai phần còn lại.
- Phạm vi ở đây là tạo ảnh và manifest, không tự sửa C#/Angular/SQL hay publish database.

## Ảnh và nhận diện tham chiếu

- **HeroId 1 — K Cởi Trần**. [Ảnh tham chiếu ID 1](../HrkUi/src/assets/images/dcs-game/heroes/kiet.png). Nam tóc đen, cởi trần, quần đen, găng/cánh tay kim loại và vũ khí công nghệ lớn phát sáng xanh lam. Dùng xanh điện/cyan, thép bạc; giữ dáng vũ khí trong ảnh.
- **HeroId 2 — Nam Deadline**. [Ảnh tham chiếu ID 2](../HrkUi/src/assets/images/dcs-game/heroes/trg-kiet-covid.png). Nam đeo kính gọng đen, tóc rẽ, thân trên lộ cơ bắp với dây đai y tế, các ống thuốc quanh thắt lưng và ống tiêm công nghệ khổng lồ trên vai. Tông trắng, cyan, xanh y tế.
- **HeroId 3 — Chuẩn Men**. [Ảnh tham chiếu ID 3](../HrkUi/src/assets/images/dcs-game/heroes/ricardo-milos.png). Nam cơ bắp, khăn trùm đầu đỏ, thân trên không áo, ánh sáng crimson bao quanh và tư thế đấm hướng ra trước. Nhấn găng/nắm đấm, cơ tay và sắc đỏ; cắt khung phần thân trên.
- **HeroId 4 — Coder Bảnh**. [Ảnh tham chiếu ID 4](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-hs.png). Nam sinh tóc đen, áo đồng phục trắng viền xanh, quần xanh sẫm, ôm sách và mang cặp, cẳng tay có chi tiết công nghệ. Dùng sách, trang giấy và ánh sáng học thuật xanh/vàng.
- **HeroId 5 — Tester Đẹp**. [Ảnh tham chiếu ID 5](../HrkUi/src/assets/images/dcs-game/heroes/nghiaphuc-bongtoi.png). Pháp sư nam đội mũ trùm, áo giáp/áo choàng đen tím với gai lớn, cầm sách hắc ám. Dùng đen, tím, bạc; sách và khiên bóng tối là biểu tượng chủ đạo.
- **HeroId 6 — Tướng Long Quân Đội**. [Ảnh tham chiếu ID 6](../HrkUi/src/assets/images/dcs-game/heroes/tuonglong-quandoi.png). Nam mặc quân phục xanh ô liu, huân chương, kính râm đen, tư thế khom sẵn sàng tác chiến. Dùng radar cổ tay, tên lửa, xanh quân đội và điểm sáng cam.
- **HeroId 7 — PM Hối Hả**. [Ảnh tham chiếu ID 7](../HrkUi/src/assets/images/dcs-game/heroes/quangvinh-barber.png). Nam tóc vuốt, kính màu vàng, áo đen và tạp dề da nâu kiểu barber, đai dụng cụ và vòng cổ tay kim loại. Dùng kéo/dụng cụ barber và hai quỹ đạo đổi chỗ; bám mô tả hiện tại dù tên hero là PM Hối Hả.
- **HeroId 8 — QA Kỹ Tính**. [Ảnh tham chiếu ID 8](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-cobac.png). Nam tóc sáng, trang phục đỏ đen mang chủ đề cờ bạc, xúc xắc/thẻ bài và găng công nghệ có ánh cyan. Dùng đỏ, vàng, cyan và quỹ đạo thẻ bài; không chép chữ trên quần áo vào icon.
- **HeroId 9 — Kiet Noel**. [Ảnh tham chiếu ID 9](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-noel.png). Nam đội mũ Noel đỏ, bộ đồ Santa không tay, găng xanh, túi quà lớn và các hộp quà sau vai. Dùng đỏ, xanh lá, vàng ấm; nhấn quà và ánh sáng hồi phục.
- **HeroId 10 — Hoàng Nguyên**. [Ảnh tham chiếu ID 10](../HrkUi/src/assets/images/dcs-game/heroes/hoang-nguyen-gymer.png). Nam lực sĩ tóc đen, khăn quanh cổ, quần short đen, tạ/thanh đòn rất lớn trên vai và bình nước sáng màu. Dùng thanh tạ, cơ tay, mảnh đất đá và ánh vàng/cam.
- **HeroId 12 — Thanh Thái Aura**. [Ảnh tham chiếu ID 12](../HrkUi/src/assets/images/dcs-game/heroes/thanh-thai-aura.png). Nhân vật trùm áo choàng đỏ rách, một tay che mặt, tay kia cầm chổi, giáp/áo tối bên dưới. Giữ đúng động tác facepalm, chổi và sét đỏ; không biến chổi thành kiếm hoặc pháp trượng.
- **HeroId 13 — Nghĩa Phục Prime**. [Ảnh tham chiếu ID 13](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png). Nam mặc giáp hạng nặng xanh lam, thép bạc, điểm vàng, cầm khiên tháp khổng lồ có đường năng lượng xanh. Dùng khiên và kiến trúc thành trì; cảm giác vững chắc, bảo hộ.
- **HeroId 26 — Kiệt Bác Sĩ**. [Ảnh tham chiếu ID 26](../HrkUi/src/assets/images/dcs-game/heroes/kiet-bac-si-epic.png). Nam mặc áo blouse trắng/cyan, khẩu trang y tế, găng tay và chi tiết công nghệ trên tay, cầm cầu máy quét sinh lực. Có chi tiết vàng trên đầu theo ảnh; chủ đề y tế tương lai.
- **HeroId 27 — Trường Kiệt Chu Mỏ**. [Ảnh tham chiếu ID 27](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-chu-mo-epic.png). Nam tóc đen, áo khoác đen điểm magenta, tư thế chiến đấu, tay tạo vòng năng lượng tím hồng. Dùng cử chỉ thổi hôn và sóng cộng hưởng magenta; không đổi sang thiết kế bác sĩ.
- **HeroId 28 — Tiến Dũng Tổng Đài**. [Ảnh tham chiếu ID 28](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-tong-dai-epic.png). Nam đeo kính, trang phục xanh navy kiểu áo choàng công nghệ, tay thao tác bảng giao tiếp phát sáng cyan, đường liên lạc vàng. Dùng giao diện liên lạc trừu tượng, không chữ.
- **HeroId 29 — Quốc Nhân Giả Diện**. [Ảnh tham chiếu ID 29](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-gia-dien-epic.png). Nam tóc đen, mặt nạ bạc, áo choàng xanh đen có hoa văn trắng, quần đen, vũ khí lưỡi cong và điện xanh. Tập trung mặt nạ, đòn cắt và dư ảnh; không thêm gương mặt người khác.
- **HeroId 30 — Cậu Vàng Mặt Lạnh**. [Ảnh tham chiếu ID 30](../HrkUi/src/assets/images/dcs-game/heroes/cau-vang-mat-lanh-epic.png). Chó Shiba lông vàng, ngồi điềm nhiên, áo choàng/giáp đỏ nâu, chuông ngọc ở cổ và khiên tròn bên hông. Giữ là chó bốn chân, không biến thành người đầu chó.
- **HeroId 32 — Kiệt Mái Xéo**. [Ảnh tham chiếu ID 32](../HrkUi/src/assets/images/dcs-game/heroes/kiet-mai-xeo.jpg). Nam tóc đen mái xéo, trang phục/giáp tối xanh teal, kiếm lớn có năng lượng xanh ngọc và dải áo chuyển động. Nhấn đường kiếm và gió, không lẫn tạo hình áo tốt nghiệp.
- **HeroId 33 — Trường Kiệt Tốt Nghiệp Cấp 3**. [Ảnh tham chiếu ID 33](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png). Nam đội mũ tốt nghiệp đỏ, lễ phục đỏ vàng rất nhiều chi tiết, cầm cuộn bằng tốt nghiệp. Dùng cuộn bằng, áo choàng và khiên vàng; tính cách thủ hộ đứng tuyến đầu.
- **HeroId 34 — Quốc Nhân Tốt Nghiệp Cấp 3**. [Ảnh tham chiếu ID 34](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png). Nam đeo kính, mũ tốt nghiệp đỏ, lễ phục đỏ vàng, điều khiển sách mở và các ký hiệu năng lượng cam. Nhấn sách, luận điểm và ấn chú trừu tượng, không viết chữ có thể đọc.
- **HeroId 36 — Quốc Nhân Chạy Ngay Đi**. [Ảnh tham chiếu ID 36](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png). Nam tóc đỏ, áo giáp/áo choàng đen đỏ, các dải lửa và ấn chú đỏ xoay quanh tay. Dùng nến đỏ và lửa ma thuật theo kỹ năng, không biến thành nhân vật tốt nghiệp.

## Manifest 35 kỹ năng bắt buộc

Tên kỹ năng bên dưới là dữ liệu hiện tại. Mô tả gameplay hướng dẫn hình ảnh; không đưa thông số hoặc chữ vào ảnh. “Ý tưởng” là hướng mỹ thuật đề xuất, không phải thay đổi nghiệp vụ.

### 1. Đánh Thường

- SkillId: `NORMAL_ATTACK`. Loại: NORMAL. HeroId: 1, 2, 4, 5, 6, 7, 8, 10.
- File master đề xuất: `normal-attack.png`.
- Tham chiếu: Icon chung trung tính; không lấy riêng khuôn mặt của bất kỳ hero nào.
- Gameplay hiện tại: Tấn công vật lý cơ bản gây sát thương chuẩn.
- Ý tưởng hình ảnh: Một cú đánh vật lý dứt khoát: nắm đấm có găng/giáp trung tính, vệt xung lực gọn, một điểm va chạm sáng. Đây là icon dùng chung cho tám hero nên không có khuôn mặt, đồng phục hoặc đạo cụ chỉ thuộc một hero.

### 2. Phán Quyết Sấm Sét Cởi Trần

- SkillId: `HEAVENLY_JUDGMENT`. Loại: ENERGY. HeroId: 1.
- File master đề xuất: `heavenly-judgment.png`.
- Tham chiếu: [Ảnh tham chiếu ID 1](../HrkUi/src/assets/images/dcs-game/heroes/kiet.png).
- Gameplay hiện tại: Tuyệt kỹ sấm sét hủy diệt toàn bộ kẻ địch trên chiến trường.
- Ý tưởng hình ảnh: Cánh tay/vũ khí công nghệ của K Cởi Trần hướng lên, dòng sét cyan giáng xuống một cụm bóng địch nhỏ. Điểm tập trung là giao điểm sét và vũ khí, cảm giác phán quyết diện rộng.

### 3. Pháo Quang Phổ Tiệt Trùng

- SkillId: `VAX_A_MILLION_SANITZATION`. Loại: ENERGY. HeroId: 2.
- File master đề xuất: `vax-a-million-sanitzation.png`.
- Tham chiếu: [Ảnh tham chiếu ID 2](../HrkUi/src/assets/images/dcs-game/heroes/trg-kiet-covid.png).
- Gameplay hiện tại: Nam Deadline rút ống tiêm Vax-A-Million bắn luồng laser khử khuẩn cực mạnh quét sạch toàn bộ kẻ địch trên đường thẳng đối diện.
- Ý tưởng hình ảnh: Ống tiêm khổng lồ đúng kiểu ảnh Nam Deadline phóng tia laser khử khuẩn trắng-cyan xuyên một đường thẳng. Ống tiêm là vật thể chính, khuôn mặt đeo kính chỉ chiếm một góc.

### 4. Cú Đấm Nam Thần

- SkillId: `CHUAN_MEN_BASIC`. Loại: NORMAL. HeroId: 3.
- File master đề xuất: `chuan-men-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 3](../HrkUi/src/assets/images/dcs-game/heroes/ricardo-milos.png).
- Gameplay hiện tại: Chuẩn Men tấn công một mục tiêu, gây 110% ATK sát thương vật lý. Đòn đánh có thể chí mạng.
- Ý tưởng hình ảnh: Cận nắm đấm cơ bắp của Chuẩn Men tiến về người xem, khăn đỏ và một phần gương mặt ở hậu cảnh; một cú đấm gọn, năng lượng đỏ vừa phải.

### 5. Ricardo Milos!

- SkillId: `RICARDO_MILOS`. Loại: ENERGY. HeroId: 3.
- File master đề xuất: `ricardo-milos.png`.
- Tham chiếu: [Ảnh tham chiếu ID 3](../HrkUi/src/assets/images/dcs-game/heroes/ricardo-milos.png).
- Gameplay hiện tại: Chuẩn Men tung cú đấm Crimson uy lực gây 250% ATK sát thương vật lý, làm Choáng 1 lượt mục tiêu hàng sau cùng làn và nhận Phong Thái Nam Thần (+30% DEF, +30% Kháng Phép, +10% sát thương/tầng). Khi đủ 6 tầng, giải phóng Thiên Giáng Nam Thần gây 175% ATK AoE toàn đội và Choáng ngẫu nhiên 1 mục tiêu.
- Ý tưởng hình ảnh: Cú đấm crimson cực mạnh của Chuẩn Men; nắm đấm tiền cảnh, các vòng khí đỏ và một dấu giáng từ trên cao tượng trưng bùng nổ phong thái. Giữ khác rõ icon cú đấm cơ bản bằng lực nổ và quy mô.

### 6. Kiến Thức Sang Chấn

- SkillId: `RANDOM_KNOWLEDGE_DROP`. Loại: ENERGY. HeroId: 4.
- File master đề xuất: `random-knowledge-drop.png`.
- Tham chiếu: [Ảnh tham chiếu ID 4](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-hs.png).
- Gameplay hiện tại: Coder Bảnh triệu hồi cuốn sách giáo khoa khổng lồ từ trên trời giáng xuống đầu một kẻ địch ngẫu nhiên.
- Ý tưởng hình ảnh: Cuốn sách giáo khoa khổng lồ rơi chéo xuống như thiên thạch, lật trang và tạo một vòng xung kích; cổ tay công nghệ/đồng phục trắng-xanh của Coder Bảnh làm chi tiết nhận diện.

### 7. Giáp Hư Không

- SkillId: `DARK_KNOWLEDGE_SHIELD_CONVERSION`. Loại: ENERGY. HeroId: 5.
- File master đề xuất: `dark-knowledge-shield-conversion.png`.
- Tham chiếu: [Ảnh tham chiếu ID 5](../HrkUi/src/assets/images/dcs-game/heroes/nghiaphuc-bongtoi.png).
- Gameplay hiện tại: Nghĩa Phúc triệu hồi sách ma thuật hắc ám khổng lồ đè bẹp toàn bộ kẻ địch, hấp thụ 100% sát thương gây ra để tạo thành Giáp Bóng Tối bảo vệ bản thân.
- Ý tưởng hình ảnh: Sách đen tím mở ra hấp thụ các mảnh năng lượng từ va chạm, biến thành vòng khiên bóng tối phía trước găng tay của Tester Đẹp. Phải thể hiện đồng thời sách và chuyển đổi sang giáp.

### 8. Oanh Tạc Hàng Sau

- SkillId: `TACTICAL_AIR_STRIKE`. Loại: ENERGY. HeroId: 6.
- File master đề xuất: `tactical-air-strike.png`.
- Tham chiếu: [Ảnh tham chiếu ID 6](../HrkUi/src/assets/images/dcs-game/heroes/tuonglong-quandoi.png).
- Gameplay hiện tại: Tướng Long kích hoạt radar cổ tay kêu gọi 3 tên lửa hành trình oanh tạc toàn bộ hàng sau kẻ địch, gây sát thương trung bình và Đánh Dấu mục tiêu.
- Ý tưởng hình ảnh: Cổ tay quân phục kích radar xanh, ba tên lửa cam lao chéo về các bóng địch phía xa. Ba tên lửa, tâm ngắm và đường bay đọc được ở kích thước nhỏ.

### 9. Đổi Ngôi Đầu Độc

- SkillId: `DOI_NGOI_DAU_DOC`. Loại: ENERGY. HeroId: 7.
- File master đề xuất: `doi-ngoi-dau-doc.png`.
- Tham chiếu: [Ảnh tham chiếu ID 7](../HrkUi/src/assets/images/dcs-game/heroes/quangvinh-barber.png).
- Gameplay hiện tại: Vinh Barber hoán đổi vị trí của 2 kẻ địch (1 hàng trước, 1 hàng sau) và giảm 15% tốc độ của chúng.
- Ý tưởng hình ảnh: Hai bóng mục tiêu trước/sau được kéo hoán đổi qua hai vòng năng lượng giao nhau; kéo barber và bàn tay đeo vòng là dấu nhận diện PM Hối Hả. Không vẽ đầu độc gây chảy máu: mô tả hiện tại là đổi chỗ và giảm tốc.

### 10. Lệnh All-In Hủy Diệt

- SkillId: `FATAL_ALL_IN_DIRECTIVE`. Loại: ENERGY. HeroId: 8.
- File master đề xuất: `fatal-all-in-directive.png`.
- Tham chiếu: [Ảnh tham chiếu ID 8](../HrkUi/src/assets/images/dcs-game/heroes/vantrong-cobac.png).
- Gameplay hiện tại: Tấn công 4 địch ngẫu nhiên. Nếu hạ gục trên 2 mục tiêu, hồi 20% Máu tối đa và tăng 30% Công trong 2 lượt. Nếu thất bại, giảm 50% Thủ và bị câm lặng trong 2 lượt.
- Ý tưởng hình ảnh: Nắm tay/cánh tay của QA Kỹ Tính tung xúc xắc sáng và thẻ bài đỏ thành quỹ đạo nổ chéo. Một xúc xắc lớn tiền cảnh, bốn dấu mục tiêu phụ nhỏ; cảm giác đánh cược tất tay, không có chữ ALL-IN.

### 11. Hồi Máu Cơ Bản

- SkillId: `BASIC_RANDOM_HEAL`. Loại: NORMAL. HeroId: 9.
- File master đề xuất: `basic-random-heal.png`.
- Tham chiếu: [Ảnh tham chiếu ID 9](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-noel.png).
- Gameplay hiện tại: Hồi phục cho một đồng minh còn sống được chọn ngẫu nhiên.
- Ý tưởng hình ảnh: Bàn tay găng xanh của Kiet Noel nâng một đốm sáng hồi phục xanh-vàng truyền về một bóng đồng minh nhỏ; chút viền tay áo Santa đỏ. Không dùng biểu tượng chữ hoặc nhãn số.

### 12. Quà Tặng Đêm Đông

- SkillId: `WINTER_NIGHT_BLESSINGS`. Loại: ENERGY. HeroId: 9.
- File master đề xuất: `winter-night-blessings.png`.
- Tham chiếu: [Ảnh tham chiếu ID 9](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-noel.png).
- Gameplay hiện tại: Noel quăng bao quà hồi phục 30% HP tối đa cho tất cả đồng đội, bảo vệ 2 đồng minh ngẫu nhiên bằng Quà Bảo Kê (giảm 50% sát thương gánh chịu và chuyển hướng sang Noel) và tăng cho Noel khả năng giảm 40% sát thương trong 2 lượt.
- Ý tưởng hình ảnh: Túi/hộp quà Noel bật mở với ánh sáng vàng ấm lan thành vòm bảo hộ, tuyết và tia hồi phục xanh lá. Thể hiện bảo vệ cả đội nhưng chỉ một hộp quà lớn làm điểm nhấn.

### 13. Deadlift Địa Chấn

- SkillId: `DEADLIFT_DIA_CHAN`. Loại: ENERGY. HeroId: 10.
- File master đề xuất: `deadlift-dia-chan.png`.
- Tham chiếu: [Ảnh tham chiếu ID 10](../HrkUi/src/assets/images/dcs-game/heroes/hoang-nguyen-gymer.png).
- Gameplay hiện tại: Hoàng Nguyên thực hiện động tác kéo tạ Deadlift cực đại và nện mạnh thanh đòn xuống đất, khiêu khích toàn bộ hàng trước đối thủ trong 2 lượt, giải phóng lực cơ bắp tạo lớp giáp chắn và phản lại 30% sát thương nhận vào.
- Ý tưởng hình ảnh: Thanh tạ khổng lồ nện xuống mặt đất tạo vết nứt và vành xung kích vàng cam; hai tay lực sĩ nắm thanh đòn, khăn tập làm chi tiết nhận diện. Không biến thành nổ súng.

### 14. Quét Cho Có

- SkillId: `THANH_THAI_DISRESPECTFUL_SWEEP`. Loại: NORMAL. HeroId: 12.
- File master đề xuất: `thanh-thai-disrespectful-sweep.png`.
- Tham chiếu: [Ảnh tham chiếu ID 12](../HrkUi/src/assets/images/dcs-game/heroes/thanh-thai-aura.png).
- Gameplay hiện tại: Thanh Thái Aura vẫn giữ một tay che mặt, dùng tay còn lại quét cây chổi một cách hờ hững như đang phủi một thứ không đáng quan tâm. Gây 70% ATK Sát thương Vật lý và 60% Magic Damage Sát thương Phép. Nhận +10 Bá Khí. Ở trạng thái Full Aura Farming, đòn đánh có Độ Chính Xác Tuyệt Đối và áp dụng 1 tầng Mất Tự Tin.
- Ý tưởng hình ảnh: Thanh Thái vẫn che mặt bằng một tay, tay kia quét chổi hờ hững thành một cung đỏ ngắn; tàn bụi và một tia sáng nhẹ. Biểu cảm bất cần, mức hiệu ứng nhỏ hơn kỹ năng nộ.

### 15. Lôi Chổi Xích Hồng

- SkillId: `THANH_THAI_CRIMSON_BROOM_LIGHTNING`. Loại: ENERGY. HeroId: 12.
- File master đề xuất: `thanh-thai-crimson-broom-lightning.png`.
- Tham chiếu: [Ảnh tham chiếu ID 12](../HrkUi/src/assets/images/dcs-game/heroes/thanh-thai-aura.png).
- Gameplay hiện tại: Phóng sét đỏ gây sát thương vật lý và phép, mặc định lan 3 lượt và khi đủ 100 Bá Khí lan 4 lượt rồi tiêu hao 100 Bá Khí. Lượt lan thiếu được chia đều vào các mục tiêu đã trúng. Mỗi mục tiêu có 40% nhận một tầng Mất Tự Tin; đủ 3 tầng sẽ phát nổ.
- Ý tưởng hình ảnh: Đầu chổi phát ra sét đỏ phân nhánh qua nhiều điểm, một góc hood đỏ/động tác facepalm giúp nhận diện. Giữ chổi rõ nét, sét crimson mạnh và nhịp lan liên hoàn.

### 16. Khiên Này Có Bảo Hành

- SkillId: `PRIME_SHIELD_WARRANTY`. Loại: NORMAL. HeroId: 13.
- File master đề xuất: `prime-shield-warranty.png`.
- Tham chiếu: [Ảnh tham chiếu ID 13](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png).
- Gameplay hiện tại: Nghĩa Phục Prime dùng khiên đánh một kẻ địch, gây 90% ATK sát thương vật lý. Khi đánh trúng, tạo khiên bằng 8% Max HP của Nghĩa Phục Prime cho đồng minh có phần trăm máu thấp nhất trong 2 lượt (nếu đã có khiên thì hồi thêm 4% Max HP và làm mới thời gian). Đồng thời Nghĩa Phục Prime nhận 1 tầng Kiên Cố (+5% DEF và +5% Kháng Phép, tối đa 4 tầng). Khi đạt 4 tầng Kiên Cố, tạo khiên bằng 12% Max HP cho bản thân và giải phóng toàn bộ tầng Kiên Cố.
- Ý tưởng hình ảnh: Khiên tháp xanh-bạc của Nghĩa Phục Prime va chạm phía trước; một khiên năng lượng nhỏ xuất hiện bảo vệ bóng đồng minh. Tập trung bề mặt khiên và ánh bảo hộ xanh.

### 17. Thành Trì Prime: Không Ai Được Phép Ngã

- SkillId: `PRIME_FORTRESS_CHARGE`. Loại: ENERGY. HeroId: 13.
- File master đề xuất: `prime-fortress-charge.png`.
- Tham chiếu: [Ảnh tham chiếu ID 13](../HrkUi/src/assets/images/dcs-game/heroes/nghia-phuc-prime.png).
- Gameplay hiện tại: Dựng thành trì năng lượng khổng lồ lao thẳng sang đội hình đối phương, gây 60% ATK sát thương vật lý lên toàn bộ kẻ địch (không crit). Kẻ địch trúng đòn nhận hiệu ứng Lung Lay (trừ 15 điểm thanh hành động và giảm 10% Tốc độ trong 1 lượt). Chọn ngẫu nhiên tối đa 3 kẻ địch và gây hiệu ứng Vỡ Trận (giảm 15% sát thương gây ra trong 2 lượt). Sau đó thành trì quay về bao phủ toàn bộ đồng minh, tạo khiên bằng 10% Max HP + 120% DEF của Nghĩa Phục Prime (tối đa 25% Max HP của mục tiêu) trong 2 lượt, và Nghĩa Phục Prime nhận trạng thái Hộ Vệ Prime trong 2 lượt: chuyển hướng 35% sát thương trực tiếp từ đồng minh về bản thân (không để máu tụt dưới 1 HP). Mỗi lần nhận sát thương thay tích 1 tầng Áp Lực (tối đa 5 tầng). Khi đạt 5 tầng hoặc khi Hộ Vệ Prime kết thúc, giải phóng Áp Lực: hồi 2% Max HP và gây 20% DEF sát thương vật lý lên toàn bộ kẻ địch với mỗi tầng Áp Lực tích lũy.
- Ý tưởng hình ảnh: Thành trì năng lượng xanh khổng lồ có hình thái từ khiên tháp lao chéo, rồi tạo vòm che chở phía sau. Nhấn một cấu trúc thành trì, vài bóng đồng minh nhỏ và đường xung lực rõ ràng.

### 18. Chẩn Mạch Từ Xa

- SkillId: `KIET_BAC_SI_BASIC`. Loại: NORMAL. HeroId: 26.
- File master đề xuất: `kiet-bac-si-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 26](../HrkUi/src/assets/images/dcs-game/heroes/kiet-bac-si-epic.png).
- Gameplay hiện tại: Thả máy quét sinh lực từ xa hồi phục 14% Max HP của bản thân cho đồng minh có % HP thấp nhất, đồng thời tăng 10% Kháng hiệu ứng cho mục tiêu trong 1 lượt.
- Ý tưởng hình ảnh: Máy quét sinh lực hình cầu cyan lơ lửng phía trên bàn tay bác sĩ đeo găng, một vòng quét truyền hồi phục tới đồng minh; áo blouse và khẩu trang hiện thoáng trong hậu cảnh.

### 19. Phác Đồ Cấp Cứu

- SkillId: `KIET_BAC_SI_EMERGENCY_PROTOCOL`. Loại: ENERGY. HeroId: 26.
- File master đề xuất: `kiet-bac-si-emergency-protocol.png`.
- Tham chiếu: [Ảnh tham chiếu ID 26](../HrkUi/src/assets/images/dcs-game/heroes/kiet-bac-si-epic.png).
- Gameplay hiện tại: Kích hoạt phác đồ cấp cứu toàn diện, hồi phục 20% Max HP của bản thân cho tất cả đồng minh và tăng 15% Kháng hiệu ứng trong 2 lượt.
- Ý tưởng hình ảnh: Bác sĩ giơ tay kích hoạt hạt nhân hồi phục cyan-trắng lan ra ba luồng cứu trợ và khiên kháng hiệu ứng mảnh. Khác icon quét cơ bản bằng quy mô toàn đội và ánh sáng mạnh.

### 20. Hôn Gió Cảnh Cáo

- SkillId: `TRUONG_KIET_CHU_MO_BASIC`. Loại: NORMAL. HeroId: 27.
- File master đề xuất: `truong-kiet-chu-mo-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 27](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-chu-mo-epic.png).
- Gameplay hiện tại: Phóng luồng sóng âm từ nụ hôn gió gây 115% ATK Sát thương Vật lý lên mục tiêu, có 30% giảm 15% Độ Chính Xác của mục tiêu trong 1 lượt.
- Ý tưởng hình ảnh: Cận cử chỉ thổi hôn, một vòng sóng âm magenta bay chéo từ ngón tay/môi về mục tiêu; giữ tóc và áo đen tím của nhân vật. Hiệu ứng vừa phải, không lãng mạn đôi lứa.

### 21. Nụ Hôn Đoạt Hồn

- SkillId: `TRUONG_KIET_SOUL_KISS`. Loại: ENERGY. HeroId: 27.
- File master đề xuất: `truong-kiet-soul-kiss.png`.
- Tham chiếu: [Ảnh tham chiếu ID 27](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-chu-mo-epic.png).
- Gameplay hiện tại: Dồn năng lượng hội tụ thành nụ hôn cộng hưởng âm ba cực đại, gây 205% ATK Sát thương Vật lý lên mục tiêu đơn và có 45% khiến mục tiêu Hoảng Loạn trong 1 lượt (không thể nhận khiên).
- Ý tưởng hình ảnh: Một dấu hôn cộng hưởng magenta khổng lồ hình vòng sóng âm xuyên qua bóng mục tiêu, mảnh linh ảnh tím rung vỡ; khuôn mặt/cổ áo đúng nhân vật. Không dùng máu me hay chữ.

### 22. Ping Cuộc Gọi

- SkillId: `TIEN_DUNG_TONG_DAI_BASIC`. Loại: NORMAL. HeroId: 28.
- File master đề xuất: `tien-dung-tong-dai-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 28](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-tong-dai-epic.png).
- Gameplay hiện tại: Phóng tín hiệu viễn thông dữ liệu gây 105% Magic Damage Sát thương Phép lên mục tiêu, có 25% làm Câm Lặng mục tiêu trong 1 lượt.
- Ý tưởng hình ảnh: Bảng gọi hologram cyan nhỏ từ bàn tay Tiến Dũng phóng một xung tín hiệu sắc vào mục tiêu, một vòng đứt sóng gợi câm lặng. UI trừu tượng hoàn toàn không chữ.

### 23. Hội Nghị Khẩn Cấp

- SkillId: `TIEN_DUNG_EMERGENCY_CONFERENCE`. Loại: ENERGY. HeroId: 28.
- File master đề xuất: `tien-dung-emergency-conference.png`.
- Tham chiếu: [Ảnh tham chiếu ID 28](../HrkUi/src/assets/images/dcs-game/heroes/tien-dung-tong-dai-epic.png).
- Gameplay hiện tại: Mở bảng hội nghị viễn thông khẩn cấp, phóng chùm tia dữ liệu gây 90% Magic Damage Sát thương Phép lên toàn bộ kẻ địch. Mỗi mục tiêu độc lập có 40% bị lùi 15 điểm thanh hành động.
- Ý tưởng hình ảnh: Một bảng hội nghị hologram cyan lớn tách thành nhiều chùm dữ liệu tới các bóng địch; Tiến Dũng đeo kính ở một góc, các tia liên lạc tạo hình quạt rõ ràng.

### 24. Vết Cắt Ngụy Trang

- SkillId: `QUOC_NHAN_GIA_DIEN_BASIC`. Loại: NORMAL. HeroId: 29.
- File master đề xuất: `quoc-nhan-gia-dien-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 29](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-gia-dien-epic.png).
- Gameplay hiện tại: Ẩn mình lướt chém bất ngờ gây 120% ATK Sát thương Vật lý lên mục tiêu, có 35% áp dụng Chảy Máu gây 30% ATK mỗi đầu lượt trong 2 lượt.
- Ý tưởng hình ảnh: Lưỡi cong cyan lướt qua mặt nạ bạc và để lại một đường cắt đỏ rất nhỏ tượng trưng chảy máu; một đòn bất ngờ đơn lẻ, không gore.

### 25. Dạ Hành Phân Ảnh

- SkillId: `QUOC_NHAN_NIGHT_PHANTOMS`. Loại: ENERGY. HeroId: 29.
- File master đề xuất: `quoc-nhan-night-phantoms.png`.
- Tham chiếu: [Ảnh tham chiếu ID 29](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-gia-dien-epic.png).
- Gameplay hiện tại: Phân tách thành các dư ảnh đêm truy kích hàng sau kẻ địch, gây 125% ATK Sát thương Vật lý lên mỗi kẻ địch hàng sau. Sau đòn đánh, bản thân nhận 15% Tỷ lệ Chí mạng trong 2 lượt.
- Ý tưởng hình ảnh: Ba dư ảnh xanh đen của sát thủ đeo mặt nạ lao chéo trong đêm, vũ khí tạo nhiều cung cyan hội tụ. Giữ mặt nạ và áo choàng trắng-xanh thống nhất, nhấn truy kích hàng sau.

### 26. Ngồi Im Phán Xét

- SkillId: `CAU_VANG_MAT_LANH_BASIC`. Loại: NORMAL. HeroId: 30.
- File master đề xuất: `cau-vang-mat-lanh-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 30](../HrkUi/src/assets/images/dcs-game/heroes/cau-vang-mat-lanh-epic.png).
- Gameplay hiện tại: Điềm nhiên ngồi nhìn và rung chuông ngọc gây 100% ATK Sát thương Vật lý lên mục tiêu. Sau đòn đánh, bản thân tự tăng 15% DEF trong 2 lượt.
- Ý tưởng hình ảnh: Cận gương mặt Shiba ngồi bình thản, chuông ngọc trước ngực rung một vòng sóng vàng mảnh; khiên tròn nằm trong góc bố cục. Cảm giác điềm nhiên phán xét, không gầm gừ.

### 27. Bình Thản Che Chở

- SkillId: `CAU_VANG_CALM_GUARD`. Loại: ENERGY. HeroId: 30.
- File master đề xuất: `cau-vang-calm-guard.png`.
- Tham chiếu: [Ảnh tham chiếu ID 30](../HrkUi/src/assets/images/dcs-game/heroes/cau-vang-mat-lanh-epic.png).
- Gameplay hiện tại: Rung chuông ngọc bảo hộ tạo dấu chân ánh sáng che chở toàn đội, cung cấp Khiên bằng 12% Max HP của bản thân trong 2 lượt và giảm 12% Sát thương phải nhận cho toàn đội trong 2 lượt.
- Ý tưởng hình ảnh: Shiba bình thản đứng sau chuông ngọc phát sáng, dấu chân ánh sáng tạo vòm khiên vàng-ngọc che một cụm đồng minh. Giữ biểu cảm điềm tĩnh và thân hình chó.

### 28. Đường Kiếm Mái Xéo

- SkillId: `KIET_MAI_XEO_BASIC`. Loại: NORMAL. HeroId: 32.
- File master đề xuất: `kiet-mai-xeo-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 32](../HrkUi/src/assets/images/dcs-game/heroes/kiet-mai-xeo.jpg).
- Gameplay hiện tại: Gây 125% ATK sát thương vật lý lên một kẻ địch. Đòn đánh có thể chí mạng. Nếu mục tiêu ở hàng sau, nhận thêm 15% tỉ lệ chí mạng. Nếu chí mạng, nhận 1 tầng Phong Ấn (+5% SPD/tầng, tối đa 3 tầng).
- Ý tưởng hình ảnh: Kiếm xanh ngọc chém một đường chéo sắc, mái tóc xéo và một phần áo choàng tối xuất hiện sau kiếm; một vòng gió mảnh đánh dấu phong ấn.

### 29. Tam Phong Đoạn Ảnh

- SkillId: `KIET_MAI_XEO_ENERGY`. Loại: ENERGY. HeroId: 32.
- File master đề xuất: `kiet-mai-xeo-energy.png`.
- Tham chiếu: [Ảnh tham chiếu ID 32](../HrkUi/src/assets/images/dcs-game/heroes/kiet-mai-xeo.jpg).
- Gameplay hiện tại: Tấn công kẻ địch có % HP thấp nhất 3 lần, mỗi hit gây 70% ATK sát thương vật lý. Tiêu thụ toàn bộ Phong Ấn, mỗi tầng tăng 12% tổng sát thương. Nếu đủ 3 tầng, hit cuối bỏ qua 20% DEF.
- Ý tưởng hình ảnh: Ba đường kiếm xanh ngọc liên tiếp tạo một nút gió xoáy, dư ảnh của Kiệt Mái Xéo và nhát cuối bùng sáng; đúng ba nhịp chính, không thành hàng chục kiếm gây rối.

### 30. Bảo Vệ Lễ Tốt Nghiệp

- SkillId: `TRUONG_KIET_GRADUATION_BASIC`. Loại: NORMAL. HeroId: 33.
- File master đề xuất: `truong-kiet-graduation-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 33](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png).
- Gameplay hiện tại: Gây 115% ATK sát thương vật lý lên mục tiêu. Tạo khiên bằng 8% Max HP của bản thân cho đồng minh có % HP thấp nhất trong 2 lượt (tăng thành 11% Max HP nếu đang có đủ 3 Tín Chỉ). Khi nhận đòn trực tiếp nhận 1 Tín Chỉ (+6% DEF & Kháng Phép/tầng, tối đa 3).
- Ý tưởng hình ảnh: Bàn tay/lễ phục đỏ vàng và cuộn bằng dựng thành khiên ánh vàng bảo vệ một đồng minh; một động tác đánh-chắn gọn, mũ tốt nghiệp làm dấu nhận diện.

### 31. Thủ Khoa Đứng Tuyến Đầu

- SkillId: `TRUONG_KIET_GRADUATION_ENERGY`. Loại: ENERGY. HeroId: 33.
- File master đề xuất: `truong-kiet-graduation-energy.png`.
- Tham chiếu: [Ảnh tham chiếu ID 33](../HrkUi/src/assets/images/dcs-game/heroes/truong-kiet-tot-nghiep-cap-3.png).
- Gameplay hiện tại: Gây 105% ATK sát thương vật lý lên toàn bộ hàng trước đối phương. Tiêu thụ toàn bộ Tín Chỉ và tạo khiên cho toàn bộ đồng minh còn sống bằng 9% Max HP (+2% Max HP mỗi Tín Chỉ đã tiêu thụ) trong 2 lượt. Nếu tiêu thụ đủ 3 tầng, nhận 20% Giảm Sát Thương trong 2 lượt.
- Ý tưởng hình ảnh: Trường Kiệt trong lễ phục đứng tuyến đầu, cuộn bằng mở ra thành bức tường khiên vàng đỏ che cả đội; ba dấu ấn học thuật trừu tượng phát sáng phía trên, không chữ.

### 32. Nhận Xét Bên Lề

- SkillId: `QUOC_NHAN_GRADUATION_BASIC`. Loại: NORMAL. HeroId: 34.
- File master đề xuất: `quoc-nhan-graduation-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 34](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png).
- Gameplay hiện tại: Gây 120% Magic Damage sát thương phép lên một kẻ địch và khắc 1 tầng Luận Điểm trong 3 lượt (mỗi tầng tăng 4% sát thương phép nhận từ riêng Quốc Nhân, tối đa 12%). Nếu mục tiêu đã đủ 3 tầng, giảm 10% Kháng Phép trong 2 lượt (chỉ refresh, không stack).
- Ý tưởng hình ảnh: Sách mở trong tay pháp sư tốt nghiệp phát một nét luận điểm cam tới mục tiêu, ba mảnh ấn chú trừu tượng quanh trang sách; kính và mũ đỏ giữ đúng ngoại hình.

### 33. Hội Đồng Phản Biện

- SkillId: `QUOC_NHAN_GRADUATION_ENERGY`. Loại: ENERGY. HeroId: 34.
- File master đề xuất: `quoc-nhan-graduation-energy.png`.
- Tham chiếu: [Ảnh tham chiếu ID 34](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-tot-nghiep-cap-3.png).
- Gameplay hiện tại: Gây 115% Magic Damage sát thương phép lên tối đa 3 kẻ địch còn sống. Sau đó tiêu thụ toàn bộ Luận Điểm trên từng mục tiêu, mỗi tầng gây thêm 18% Magic Damage. Nếu tiêu thụ đủ 3 tầng trên mục tiêu, có 50% tỉ lệ làm Câm Lặng mục tiêu trong 1 lượt.
- Ý tưởng hình ảnh: Sách luận văn mở lớn bùng ba cụm ấn chú cam đỏ như phán quyết của hội đồng, các vòng luận điểm vỡ quanh ba bóng mục tiêu. Không vẽ người hội đồng mới, không chữ trên giấy.

### 34. Lửa Nến Xuyên Hàng

- SkillId: `QUOC_NHAN_RUN_NOW_BASIC`. Loại: NORMAL. HeroId: 36.
- File master đề xuất: `quoc-nhan-run-now-basic.png`.
- Tham chiếu: [Ảnh tham chiếu ID 36](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png).
- Gameplay hiện tại: Phóng luồng lửa ma thuật xuyên hàng dọc trước mặt. Nếu hàng có >= 2 kẻ địch, gây 60% Magic Damage cho mỗi người; nếu chỉ có 1 kẻ địch, gây 120% Magic Damage. Nếu mục tiêu trúng đòn mang dấu Chạy Ngay Đi, tiêu thụ dấu và kích hoạt vệt lửa quét dọc gây thêm 75% Magic Damage và Choáng 1 lượt.
- Ý tưởng hình ảnh: Một ngọn nến đỏ trong bàn tay giáp đen phóng luồng lửa đỏ xuyên một đường dọc, hai bóng địch nhỏ cùng làn. Tóc đỏ và cổ áo đen ở hậu cảnh.

### 35. Chạy Ngay Đi

- SkillId: `QUOC_NHAN_RUN_NOW_ENERGY`. Loại: ENERGY. HeroId: 36.
- File master đề xuất: `quoc-nhan-run-now-energy.png`.
- Tham chiếu: [Ảnh tham chiếu ID 36](../HrkUi/src/assets/images/dcs-game/heroes/quoc-nhan-chay-ngay-di.png).
- Gameplay hiện tại: Thắp nến đỏ ma mị đặt dấu ấn Chạy Ngay Đi lên toàn bộ kẻ địch còn sống ở hàng trước (nếu hàng trước hết người thì fallback sang hàng sau). Dấu ấn giảm 30% Kháng Phép trong 3 lượt và sẵn sàng phát nổ khi trúng đòn cơ bản.
- Ý tưởng hình ảnh: Nến đỏ ma mị tiền cảnh nhỏ sáp, các vòng ấn đỏ cháy trải ra thành hàng dấu nguyền, bóng Quốc Nhân tóc đỏ sau ngọn lửa. Cảm giác cảnh báo phải bỏ chạy; không viết tên kỹ năng.

## Checklist cuối

- Có đủ 35 file ứng với 35 SkillId; NORMAL_ATTACK chỉ tính một lần.
- Không nhầm hero tốt nghiệp đỏ-vàng với sát thủ mái xéo hoặc Quốc Nhân tóc đỏ.
- Không bỏ chổi/facepalm của Thanh Thái, khiên tháp của Nghĩa Phục, khẩu trang/cầu quét của bác sĩ hoặc hình thái chó của Cậu Vàng.
- Mỗi skill diễn tả đúng cơ chế chính: đơn mục tiêu, toàn đội, hồi phục, bảo hộ, dịch chuyển, chém ba nhịp, lan sét hoặc lửa xuyên hàng.
- Không có chữ/khung; không dùng một ảnh VFX như hai icon khác nhau; preview 64×64 vẫn phân biệt được từng kỹ năng.

# Hết prompt

---

<a id="prompt-refactor-vfx"></a>

# Prompt refactor hiệu ứng kỹ năng trong trận — có lưu bản cũ

Sao chép từ đoạn “Bạn đang làm việc…” đến “Hết prompt refactor VFX”. Đây là prompt triển khai animation/VFX, độc lập với prompt tạo icon ở trên. Việc thêm đoạn hướng dẫn này chưa thực hiện refactor hoặc tạo archive trong source.

Bạn đang làm việc trong repository HRK, frontend Angular nằm trong HrkUi. Hãy hoàn thiện hiệu ứng kỹ năng khi nhân vật thi triển trong trận đấu theo yêu cầu dưới đây. Thực hiện cả phần sửa luồng animation, nâng chất lượng hình ảnh, kiểm thử và hướng dẫn rollback. Không chỉ sửa SCSS hoặc tăng glow.

## 1. Mục tiêu và tài liệu đầu vào

- Đọc [báo cáo kiểm kê VFX](./skill-vfx-audit.md), đối chiếu lại source hiện tại trước khi sửa. Các con số kiểm kê là snapshot ngày 31/10/2026: 30 nhân vật, 53 SkillId; 37 SkillId thiếu timeline DB, 21 scene dùng mẫu có thể restart khi impact đổi, 15 mapping truyền input thừa. Không coi các con số đó là bất biến nếu source/DB đã đổi.
- Đọc tên, mô tả, loại kỹ năng, target, phase, event và điều kiện cường hóa thực tế. Dùng danh sách/ảnh tham chiếu nhân vật ở phần trước của tài liệu này. Nếu DB và migration cũ khác tên, giữ dữ liệu hiện tại, không đổi tên theo suy đoán.
- Mục tiêu: nhìn hành động, đạo cụ, hướng di chuyển và hit response là phân biệt được nhân vật/kỹ năng. Mỗi kỹ năng cần có nhịp chuẩn bị → thi triển/di chuyển → tác động → kết thúc phù hợp cơ chế thực tế.
- Ưu tiên sửa lỗi làm hiệu ứng bị mất/cắt/lặp trước, rồi mới bổ sung mỹ thuật. Giữ các phần đã tốt của Siba, Long Lê, Thanh Thái, Nghĩa Phục Prime và Tao là nhất.
- Giữ nghiệp vụ chiến đấu và kết quả server: sát thương, hồi máu, chí mạng, số hit, mục tiêu, tiêu hao năng lượng, stack và điều kiện cường hóa. VFX phản ánh event đã có, không tạo kết quả chiến đấu hoặc hiệu ứng trạng thái mới.

Các điểm vào cần đọc:

- [BattleSkillVfxHostComponent](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/battle-skill-vfx-host.component.ts) và [registry scene](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/battle-skill-vfx.registry.ts).
- [SkillComponent](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.ts), [template cast](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/skill/skill.component.html), [template target/hit](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/battle-character.component.html).
- [Basic effect resolver](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-effect-resolver.util.ts) và [basic renderer](../HrkUi/src/app/dcs-game/src/app/features/battle/components/battle-character/basic-skill-effect/basic-skill-effect.component.html).
- [BattleVisualTimelineService](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/battle-visual-timeline.service.ts), [animation registry](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation-registry.ts), [BattleEngineService](../HrkUi/src/app/dcs-game/src/app/core/services/battle-engine.service.ts).
- [Scene VFX hiện tại](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/scene/), [asset VFX](../HrkUi/src/assets/images/dcs-game/skill-vfx/), [asset aliases](../HrkUi/src/assets/catalog/asset-paths.json).
- [HrkSkillAnimationConfig](../Services/HRKGAME/GAME.Domain/Entities/HrkSkillAnimationConfig.cs), [HrkSkillTimelinePhase](../Services/HRKGAME/GAME.Domain/Entities/HrkSkillTimelinePhase.cs), [mapping skill DTO](../Services/HRKGAME/GAME.Application/Common/Mappings/GameDtoMapper.cs) và [migration timeline hiện tại](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline.sql).

## 2. Bắt buộc giữ bản hiệu ứng cũ và có đường khôi phục

Ưu tiên tạo archive riêng, không để hàng trăm dòng HTML/SCSS cũ bị comment xen lẫn implementation mới.

Trước lần chỉnh đầu tiên, tạo thư mục đề xuất `HrkUi/legacy/skill-vfx/pre-refactor-YYYYMMDD-HHmmss/`. Đây là đường dẫn sẽ được tạo khi triển khai, không phải thư mục đã có. Để archive ngoài cây source được Angular build/test tự động thu thập.

Archive cần có:

1. Bản sao nguyên vẹn trước chỉnh sửa của các file sẽ bị tác động: TS, HTML, SCSS, registry, resolver, timeline, code liên quan và asset nếu định thay thế. Giữ đường dẫn tương đối từ root repo trong nhánh `files/` để khôi phục đúng vị trí.
2. Manifest ghi đường dẫn gốc, checksum SHA-256, thời điểm, commit tham chiếu nếu có và danh sách file mới do lần refactor tạo ra. Snapshot phải lấy từ working tree thực tế, bao gồm chỉnh sửa chưa commit; không dùng Git HEAD thay cho nội dung người dùng đang có.
3. README giải thích cách build phiên bản mới, cách khôi phục phiên bản cũ, phạm vi dữ liệu/code được khôi phục và các giới hạn.
4. Một script khôi phục có chế độ xem trước/dry-run mặc định. Khi thực hiện, backup bản hiện hành trước rồi mới chép đúng các file có trong manifest. Kiểm tra checksum để phát hiện file đã được người dùng sửa tiếp; không ghi đè âm thầm. Không chạy git reset/clean, không xóa thư mục lớn hoặc rollback toàn bộ repo.
5. Danh sách dependency/asset/config đi kèm phiên bản cũ. Archive chỉ có scene component nhưng thiếu registry hoặc helper đã thay đổi chưa được xem là rollback đầy đủ.

Với thay đổi rất nhỏ, có thể giữ một đoạn cũ bằng comment có nhãn rõ ràng và đường dẫn archive, nhưng không coi comment là phương án backup chính. Không ghi đè asset cũ bằng ảnh mới cùng filename; dùng file mới và ghi rõ mapping.

Nếu có thay đổi timeline DB, phải có snapshot các dòng/phase bị ảnh hưởng, script cập nhật và script rollback tương ứng. Rollback chỉ tác động các SkillId/dòng do đợt refactor quản lý; không xóa cấu hình do admin chỉnh sau đó. Có kiểm tra trạng thái trước khi áp dụng để phát hiện xung đột. Rollback code đơn thuần không tự khôi phục timing DB, vì vậy tài liệu phải chỉ rõ hai phần.

Không thêm công tắc `legacy/v2` mang tính hình thức chỉ đổi scene trong khi local cast/hit, resolver và timeline vẫn dùng bộ mới. Nếu chọn hỗ trợ chuyển phiên bản runtime, phải chuyển đồng bộ toàn bộ các lớp liên quan và kiểm thử cả hai nhánh. Mức tối thiểu bắt buộc là archive đầy đủ + quy trình khôi phục đã kiểm chứng; không bắt buộc xây hai runtime song song.

## 3. Giai đoạn một — sửa nền tảng chạy VFX

### 3.1. Một cast chỉ bắt đầu một lần

- Dùng castSequence/định danh cast hiện có làm khóa. Chuyển actorActive/impactActive hoặc nhận target/event mới trong cùng cast không được gọi lại toàn bộ startSequence.
- Cập nhật dữ liệu mục tiêu và chuyển phase trên phiên đang chạy; không clear timer rồi quay về bước chuẩn bị mỗi lần input đổi.
- NgOnInit và ngOnChanges không được khởi tạo trùng cùng một cast. Cast mới cùng SkillId vẫn phải chạy lại đúng một lần.
- Hủy/cleanup đúng khi skip, kết thúc trận, đổi route hoặc destroy. Không còn timer cũ tác động cast tiếp theo.

### 3.2. Chuẩn hóa contract và renderer

- Tạo contract/context VFX có kiểu rõ ràng theo cấu trúc dự án; thống nhất skillId, actor, targets, phase, visual speed, castSequence, castEvents và trạng thái cường hóa.
- Thống nhất isEmpowered/empowered; không truyền đồng thời các input mà component không khai báo. Test bằng metadata Angular để bảo đảm host chỉ truyền input hợp lệ.
- Quyết định local caster, target hit, scene và fallback bằng cấu hình/registry rõ ràng. Một skill có scene riêng vẫn có thể cần local cast/hit hỗ trợ; tránh hiểu rằng có scene thì phải tắt mọi lớp khác.
- Loại bỏ chồng lớp ngoài ý muốn: aura ultimate chung không được tự xuất hiện dưới kỹ năng hồi phục hoặc scene đã có aura riêng. Thanh Thái không đồng thời nhận flash basic generic trắng nếu đã có chổi/sét đỏ riêng.
- Giữ fallback cho skill chưa đăng ký. Skill không có scene riêng chưa chắc thiếu VFX, vì một số hero cũ có renderer caster/target hoàn chỉnh.
- Palette/vòng chọn/cường độ ánh sáng lấy từ config presentation phù hợp; không tiếp tục lấy màu sản phẩm từ danh sách mock. Dùng cơ chế config đang có trước, chỉ mở rộng dữ liệu nếu cần và có migration cụ thể.

### 3.3. Đồng bộ timeline, tốc độ và pause

- Đối chiếu nguồn metadata DB → DTO → replay/timeline → scene. Chọn một nguồn thời gian có thẩm quyền; tránh vừa chia duration trong TS vừa chia thêm lần nữa trong CSS.
- Các timer/animation chịu cùng visual clock hoặc cơ chế điều phối tương đương. Pause/resume và đổi tốc độ giữa cast phải giữ tiến độ, không tự chạy hết các setTimeout riêng khi trận đang dừng.
- Chuẩn hóa phase và casing; có mapping cho phase riêng như PREPARE, SWEEP, PRIMARY_IMPACT, CHAIN, BROOM_RETURN. Không đổi mã phase/event hiện hữu tùy tiện làm hỏng handler hoặc replay cũ.
- Bổ sung timeline thiếu bằng script riêng, có thể chạy lại và giữ config đã tinh chỉnh ngoài phạm vi thay đổi. Không chạy lại migration mặc định cũ để ghi đè hàng loạt timing hiện có.
- NORMAL_ATTACK dùng chung cho tám hero: một SkillId hiện chỉ có một timeline chung. Phân biệt hình ảnh bằng identity của caster, không tạo bản sao nghiệp vụ chỉ để đổi VFX.
- Kiểm tra lại Siba basic khoảng 1300ms, Siba empowered khoảng 3000ms và Long Lê basic khoảng 1050ms theo source hiện tại. Đây là mốc cần giữ đủ chuyển động hoặc chỉnh lại toàn bộ sequence có chủ đích, không phải số bắt buộc phải hardcode vào mọi lớp.
- Normal/empowered của một skill phải được biểu diễn theo execution marker server. Nếu một config chỉ có một TotalDurationMs, chọn cách hỗ trợ biến thể rõ ràng, có fallback tương thích; không để cảnh cường hóa 3000ms bị hủy bởi budget 2200ms.
- Event nhiều hit phải khớp đúng hit/target. Không trì hoãn tính sát thương server để chờ animation; presentation chỉ điều phối replay của kết quả có sẵn.
- Sau khi cập nhật cấu hình, dùng luồng refresh template/cache hiện có và kiểm tra payload trận trả ra. Không sửa bằng cách bỏ qua cache hoặc cho frontend query DB.

### 3.4. Tọa độ và mục tiêu

- Neo caster/projectile/hit vào combatant thực tế, scope trong đúng battle container. Không lấy nhầm phần tử của popup hoặc trận khác có cùng ID.
- Tính đúng chuyển đổi tọa độ khi màn hình resize, zoom, scale hoặc đội hình có transform; không chỉ trừ left/top nếu hai hệ tọa độ khác tỷ lệ.
- Khi target chưa được đánh dấu active ở đầu cast, suy ra mục tiêu hợp lệ từ event của đúng cast và đúng loại tác động. Không gom tất cả targetId của buff/heal/damage thành chung một danh sách để vẽ đòn đánh.
- Không đặt giả ba đồng minh hoặc nổ giữa màn hình khi thiếu target. Nếu không tìm được anchor, degrade về hiệu ứng caster/hiệu ứng cục bộ an toàn và ghi diagnostic phù hợp.
- Cập nhật hướng trái/phải đúng một lần; không mirror kép. Giữ vị trí impact hợp lý nếu sprite chết hoặc rời DOM trước khi animation kết thúc.

## 4. Giai đoạn hai — nâng mỹ thuật năm nhân vật Epic mới

Thực hiện cả đánh thường/hồi phục cơ bản và nộ. Mỗi kỹ năng cần thay đổi hình dạng/chuyển động, không chỉ khác màu hoặc thêm nhiều blur.

### Kiệt Bác Sĩ — HeroId 26

- `KIET_BAC_SI_BASIC` / Chẩn Mạch Từ Xa: tay bác sĩ đưa máy quét ra, cầu quét chạy một vòng chẩn đoán rồi nối đường ECG đến đúng đồng minh, cuối cùng có xung hồi phục nhỏ và dấu kháng hiệu ứng nếu event có áp dụng.
- `KIET_BAC_SI_EMERGENCY_PROTOCOL` / Phác Đồ Cấp Cứu: mở thiết bị y tế trung tâm, quét theo đội hình, phát các nhánh ECG đến đồng minh thật và bùng heal đồng thời. Có nhịp đóng thiết bị/tắt ánh sáng.
- Cyan–trắng y tế, chi tiết kim loại sạch và quỹ đạo có nét ECG; khác rõ tia dữ liệu của Tiến Dũng. Giữ blouse/khẩu trang/cầu quét đúng ảnh gốc.
- Loại bỏ cảm giác chỉ có một cầu tròn và vòng sáng. Chỉ hiện heal/kháng tại đối tượng nhận event; không vẽ hồi máu thành vệt chém trúng đòn.

### Trường Kiệt Chu Mỏ — HeroId 27

- `TRUONG_KIET_CHU_MO_BASIC` / Hôn Gió Cảnh Cáo: cử chỉ tay/môi thổi hôn, sóng âm có hình dạng nhận diện bay từ caster đến target rồi làm hình ảnh mục tiêu rung/lệch nhẹ theo trạng thái.
- `TRUONG_KIET_SOUL_KISS` / Nụ Hôn Đoạt Hồn: tích một lõi cộng hưởng, nén thành luồng hôn có chuyển động xoắn, va chạm mạnh và để lại nhịp hoảng loạn nếu server áp trạng thái.
- Magenta/tím, silhouette nụ hôn/sóng âm phải đọc được trên nền tối. Không chỉ phóng một hình tròn tím hoặc dùng emoji trái tim làm toàn bộ hiệu ứng.
- Nộ rõ lực và thời gian chuẩn bị hơn basic; không tự bổ sung hút máu/hút hồn vào nghiệp vụ chỉ vì tên kỹ năng.

### Tiến Dũng Tổng Đài — HeroId 28

- `TIEN_DUNG_TONG_DAI_BASIC` / Ping Cuộc Gọi: caster thao tác một panel liên lạc, phát packet/ping có đường truyền tới địch; khi câm lặng xảy ra, tạo ngắt sóng ở đúng target.
- `TIEN_DUNG_EMERGENCY_CONFERENCE` / Hội Nghị Khẩn Cấp: panel hội nghị mở thành cấu trúc nhiều nhánh, khóa các mục tiêu rồi bắn chùm dữ liệu có thứ tự. Thể hiện tác động thanh hành động chỉ khi event xác nhận.
- Xanh hologram/navy và điểm vàng từ ngoại hình; dùng panel, node và packet để khác cầu y tế/ECG. Panel không cần chữ có thể đọc hoặc các ô UI giả che toàn màn hình.
- Tránh chỉ thay một hình chữ nhật sáng và vài đường thẳng bằng glow lớn hơn.

### Quốc Nhân Giả Diện — HeroId 29

- `QUOC_NHAN_GIA_DIEN_BASIC` / Vết Cắt Ngụy Trang: khói che ngắn, một dư ảnh đúng silhouette nhân vật lướt qua, lưỡi cong cyan cắt tại target rồi caster trở về. Chảy máu chỉ xuất hiện khi event có áp dụng.
- `QUOC_NHAN_NIGHT_PHANTOMS` / Dạ Hành Phân Ảnh: tách dư ảnh của chính nhân vật, di chuyển theo nhiều quỹ đạo đến hàng sau thật, tạo các nhịp chém và thu bóng về sau đòn.
- Giữ mặt nạ bạc, áo choàng trắng–xanh đen và lưỡi cong. Dư ảnh dùng sprite/asset có nhận diện, không chỉ ba cột/khối chữ nhật tượng trưng người.
- Không hiển thị mặt nạ trôi ở giữa trận thay cho hành động phân ảnh; không tạo hit lên hàng trước nếu server không chọn.

### Cậu Vàng Mặt Lạnh — HeroId 30

- `CAU_VANG_MAT_LANH_BASIC` / Ngồi Im Phán Xét: giữ biểu cảm chó điềm tĩnh, chuông ngọc rung một nhịp, sóng có dấu chân nhỏ đi tới mục tiêu, sau đó hiện thủ hộ bản thân theo buff thực tế.
- `CAU_VANG_CALM_GUARD` / Bình Thản Che Chở: chuông phát nhịp sâu, các dấu chân ngọc chạy đến đồng minh, dựng dome/khiên có họa tiết bảo hộ chó rồi ổn định lại thành dấu buff nhỏ.
- Vàng ấm/ngọc/đỏ nâu bám áo giáp gốc. Chó vẫn bốn chân, không nhân hóa thành người đầu chó.
- Chuông và dấu chân phải thành hình rõ ràng; tránh chỉ một hình chuông CSS nhỏ cộng các vòng tròn khó phân biệt với healer.

## 5. Giai đoạn ba — cải thiện đánh thường và nộ của sáu Rare

### Trọng Chưa Nổ — HeroId 20

- `TRONG_CHUA_NO_BASIC` / Rút Chốt Thử Thôi: thêm động tác thiết bị/chốt/bật tín hiệu để gắn chủ đề kích nổ; vẫn là đòn đánh và số mục tiêu hiện tại, không tự thêm vụ nổ diện rộng.
- `TRONG_CHUA_NO_THREE_SECONDS` / Ba Giây Chưa Nổ: đường ném parabol rõ từ tay đến target, đặt charge, nhấp nháy cảnh báo có nhịp, nổ cyan–cam có lõi/khói/mảnh vỡ rồi tan. Không để restart khiến mất đoạn phát nổ.
- Không bắt trận chờ đúng ba giây chỉ vì tên kỹ năng nếu timeline cân bằng đang khác; giữ ý nghĩa nhịp chờ thông qua trình diễn.

### Quang Vinh THCS — HeroId 21

- `QUANG_VINH_THCS_BASIC` / Trực Nhật Kiên Cường: chuyển trọng tâm sang va đập khiên/crest trường học, có lực nén và chớp tại điểm tiếp xúc, thay hai cung sáng chung.
- `QUANG_VINH_THCS_HONOR_BARRIER` / Hàng Rào Danh Dự: slam khiên, làn sóng truyền qua hàng, dựng barrier hình nhận diện trường học ở đồng minh thật.
- Tông kem, đỏ gạch, navy; phân biệt với vàng tốt nghiệp và giáp xanh Prime.

### Nguyên Xàm Lớn — HeroId 22

- `NGUYEN_XAM_LON_BASIC` / Nói Một Là Một: đòn tay/chỉ thị dứt khoát kết hợp dấu ấn uy quyền tại va chạm; khớp hình dáng nam áo caro/giáp tối.
- `NGUYEN_XAM_LON_BOSS_ENTERS` / Đại Ca Xuống Sân: dậm bước có lực, áp lực lan ra, dấu ấn đại ca xuất hiện đúng lúc và buff kết thúc rõ ràng.
- Đỏ sẫm/navy/vàng, dùng dấu ấn và trọng lượng động tác để khác chém đỏ hoặc sét đỏ của hero khác; không chỉ burst đổi màu.

### Tiến Dũng Xuân — HeroId 23

- `TIEN_DUNG_XUAN_BASIC` / Khai Bút Đầu Xuân: nét bút bắt đầu từ tay, mực chạy thành đường tới target, kết thúc bằng dấu ấn và cánh hoa nhỏ.
- `TIEN_DUNG_XUAN_TEN_THOUSAND_GLYPHS` / Vạn Tự Khai Hoa: nhiều nét thư pháp hội tụ, lan ra rồi bung hoa/đóng ấn theo event. Dùng nét chữ trừu tượng, không nhúng câu chữ khó đọc vào bitmap.
- Vàng ấm, đỏ xuân và đen mực; có nhịp viết trước khi hoa nở, tránh chỉ ring và particle rải ngẫu nhiên.

### Văn Trọng Điện Vàng — HeroId 24

- `VAN_TRONG_DIEN_VANG_BASIC` / Tĩnh Điện Má Hồng: charge ở tay/cầu điện/đặc trưng mascot, một nhánh điện vàng ngắn đến target và hit flash nhỏ.
- `VAN_TRONG_DIEN_VANG_CHAIN_LIGHTNING` / Điện Vàng Liên Hoàn: giữ các segment nối mục tiêu thật, thể hiện thứ tự lan, thời điểm tích điện và phản hồi hit/stun theo event.
- Nhấn vàng điện và đạo cụ mascot; khác cyan công nghệ của K Cởi Trần/Nam Deadline và crimson của Thanh Thái. Không tạo bolt ngẫu nhiên đánh trúng người ngoài danh sách.

### Tường Long Cấp 3 — HeroId 25

- `TUONG_LONG_CAP_3_BASIC` / Giao Bài Tận Nơi: thêm quỹ đạo giấy/bài hoặc đạo cụ phù hợp cơ chế tấn công hiện có; caster chuẩn bị, gửi tới target, hit rồi thu động tác.
- `TUONG_LONG_CAP_3_CLASS_BELL` / Chuông Vào Tiết: chuông đồng có động tác nâng/gõ rõ, sóng âm lan theo đội hình, hồi phục/tăng tốc chỉ xuất hiện tại đồng minh nhận tác động.
- Xanh lá, đồng và vàng; khác chuông ngọc/dấu chân của Cậu Vàng. Không chỉ tăng kích thước ba vòng tròn.

## 6. Giai đoạn bốn — sửa các bộ đã có nhiều hiệu ứng

Không viết lại toàn bộ chỉ để đổi style. Mỗi thay đổi phải giữ được hành động đặc trưng đã có và có bản archive.

| Nhân vật | Thay đổi cần thực hiện |
|---|---|
| K Cởi Trần | Với `HEAVENLY_JUDGMENT`, giữ phán quyết/cột sét; tách rõ charge, giáng và dư âm; giảm flash phủ sprite/HP. Basic giữ cyan công nghệ. |
| Nam Deadline | Với `VAX_A_MILLION_SANITZATION`, neo nòng/ống tiêm vào caster, beam tới đúng làn/target, có tiếp xúc ở địch. Không để luồng sáng chỉ nổi quanh ô người bắn. |
| Chuẩn Men | `CHUAN_MEN_BASIC` có nhịp đấm riêng; `RICARDO_MILOS` giữ crimson/cú đấm/biến thể cường hóa. Thống nhất vật liệu GIF/JPG/CSS; tránh một ảnh chữ nhật lộ mép trên trận. |
| Coder Bảnh | `RANDOM_KNOWLEDGE_DROP` phải thấy sách có trọng lượng: portal → rơi → nén/va chạm → trang/mảnh giấy → tan. Bỏ chữ debug lớn nếu chỉ là trang trí. |
| Tester Đẹp | `DARK_KNOWLEDGE_SHIELD_CONVERSION`: làm rõ sách gây tác động, năng lượng quay về rồi kết thành giáp. Chỉ dùng số mục tiêu/khiên server đã tính. |
| Tướng Long Quân Đội | `TACTICAL_AIR_STRIKE`: radar khóa đúng hàng, tên lửa có đường đi, nổ theo cụm có trật tự. Tránh nhân bản mây nấm quá lớn trên từng target. |
| PM Hối Hả | `DOI_NGOI_DAU_DOC`: nối đúng hai mục tiêu đổi vị trí, có động tác cắt/warp rồi kết thúc ở vị trí mới. Không đổi buff/debuff hay dịch chuyển thêm người. Giảm emoji kéo/lược thay bằng shape/asset thống nhất. |
| QA Kỹ Tính | `FATAL_ALL_IN_DIRECTIVE`: giữ chủ đề tất tay/bài/xúc xắc, giảm chữ ALL IN và emoji/nến chứng khoán rối. Đưa thành một nhịp tung, khóa mục tiêu, impact rồi nhánh kết quả theo event. |
| Kiet Noel | `BASIC_RANDOM_HEAL` và `WINTER_NIGHT_BLESSINGS`: phân biệt heal thường với hộp quà bảo kê, đường quà tới đồng minh và burst hồi phục. Không chồng aura berserker/generic ultimate lên phép hồi máu. |
| Hoàng Nguyên | `DEADLIFT_DIA_CHAN`: lực sĩ chuẩn bị kéo tạ → nâng → nện → rung/nứt đất → giáp/phản sát thương theo event. Thay emoji tạ và các vệt kiếm không liên quan bằng thanh tạ/va chạm có cùng chất liệu. |
| Tao là nhất | `HAI_BUG_SLASH`, `HAI_LAST_LAUGH`: giữ target lock, lao tới, số hit, stack chảy máu/phát nổ; sửa budget và reset trước. Flash/afterimage không che dấu hiệu đủ tầng hoặc hit cuối. |
| Thanh Thái Aura | Giữ một tay che mặt, chổi, sweep hờ hững, sét đỏ lan và Aura. Sửa resolver để basic không chồng generic trắng; chain/detonation/tiêu hao tài nguyên đúng event và không restart khi thêm target. |
| Nghĩa Phục Prime | `PRIME_SHIELD_WARRANTY`, `PRIME_FORTRESS_CHARGE`: giữ khiên tháp, lắp thành trì, lao, chấn động, quay về và dome. Điều phối một lần theo cast, tránh cleanup ở giữa đường trở về; hiển thị redirect/khiên dựa vào event có sẵn. |
| Siba Thiên Thần | `SIBA_ANGEL_GENTLE_WING`, `SIBA_CELESTIAL_PROTECTION`: giữ halo, cánh, tia thiên giới, giải hiệu ứng và biến thể đủ Ân Phúc. Bắt buộc thấy trọn đoạn blessing/thu cánh/bay lên; không sửa bằng cách bỏ đoạn kết đang bị cắt. |
| Kiệt Mái Xéo | `KIET_MAI_XEO_BASIC`, `KIET_MAI_XEO_ENERGY`: giữ teal, wind, mái xéo, ba nhịp chém; nối dấu Phong Ấn và nhát kết liễu theo event. Mỗi hit nhìn rõ, không nhân bản vệt chém liên tục ngoài số hit thật. |
| Trường Kiệt Tốt Nghiệp Cấp 3 | Hai skill `TRUONG_KIET_GRADUATION_*`: đưa bằng/mũ/crest lễ tốt nghiệp thành nhận diện; phân biệt bảo vệ một người với che cả đội, thể hiện tiêu thụ Tín Chỉ đúng event. |
| Quốc Nhân Tốt Nghiệp Cấp 3 | Hai skill `QUOC_NHAN_GRADUATION_*`: giữ sách/ấn luận điểm, cho thấy tích tầng → hội đồng phản biện → bùng nổ tiêu thụ tầng. Phân biệt sách lơ lửng/ấn cam với sách rơi của Coder Bảnh. |
| Long Lê Con Mèo | `LONG_LE_CAT_SCRATCH_BASIC`, `LONG_LE_CAT_COMPANIONS`: giữ asset mèo, đường phóng/cào/quay về và mèo đồng hành. Đủ budget cho đoạn đặt mark/quay về; ba mèo neo đúng ba đồng minh được server chọn, không tự chọn lại trong UI. |
| Quốc Nhân Chạy Ngay Đi | Hai skill `QUOC_NHAN_RUN_NOW_*`: giữ nến/sáp/lửa/ấn đỏ; thể hiện rõ cột/làn bị xuyên, đặt dấu và cú bùng khi tiêu thụ dấu. Phân biệt lửa nến với sét đỏ của Thanh Thái. |

## 7. Nguyên tắc hình ảnh, asset và hiệu năng

- Bám ngoại hình, màu, vũ khí và trang phục trong ảnh tham chiếu. Đạo cụ/cử động là nhận diện chính, ánh sáng hỗ trợ. Cùng màu vẫn phải phân biệt được qua hình dạng/chuyển động.
- Tách basic và nộ bằng quy mô, nhịp, lực va chạm và độ chi tiết. Không làm mọi basic thành cảnh nổ lớn, không làm mọi nộ thành ring sáng + rung màn hình.
- Giữ sprite, HP, trạng thái và lượt đánh đọc được. Hạn chế chớp trắng toàn màn hình, màn tối che trận và camera shake liên tục; kỹ năng hồi phục không cần rung mạnh.
- Cân đối độ dài combat. Có thể tham khảo basic khoảng 0.6–1.0s, basic đặc biệt khoảng 1.0–1.3s, nộ khoảng 1.5–3.0s tại x1, nhưng phải khớp sequence/event và không áp đồng loạt làm cắt cảnh đã có. Nộ dài hơn cần lý do cụ thể.
- Dùng SVG/CSS cho nét, rune, ripple và hình học phù hợp; tận dụng sprite/bitmap cho đạo cụ, bóng nhân vật hoặc vật liệu khi đem lại nhận diện tốt hơn. Không chỉ thêm nhiều particle để che thiếu chuyển động.
- Nếu cần ảnh mới, dùng công cụ tạo ảnh phù hợp và ảnh tham chiếu thật; kiểm tra từng asset trước khi tích hợp. Sprite/VFX nên có alpha sạch, không khung/ảnh nền vuông, không chữ/số sát thương baked vào hình. Quy cách này khác icon vuông nền kín ở prompt trước.
- Asset mới đặt trong nhánh `images/dcs-game/skill-vfx/<hero-slug>/` theo quy ước hiện có; cập nhật manifest/alias nếu cần. Không lấy icon kỹ năng làm projectile chỉ vì có ảnh sẵn, không xóa ảnh VFX dùng chung với skill khác.
- Bounded particles/DOM; ưu tiên transform/opacity, tránh blur/filter diện rộng trên quá nhiều node. Cache phép đo và chỉ đo lại khi cần, không query DOM/layout liên tục từng tick.
- Có mức giảm chuyển động/chất lượng thấp phù hợp hệ thống hiện có; vẫn giữ đường đi, impact và dấu hiệu gameplay. Cleanup observer/listener/timer khi destroy.
- Mọi nhãn trạng thái/badge mới dùng hệ thống ngôn ngữ đang có. Không nhúng tiếng Việt cố định vào ảnh hoặc hardcode một con số buff chỉ để trang trí khi config có thể đổi.

## 8. Kiểm thử và nghiệm thu bắt buộc

Viết test cho hành vi đã sửa, không sao chép implementation hoặc chỉ kiểm tra registry có key.

1. Cùng castSequence: actorActive/impactActive/targets thay đổi nhưng sequence không chạy lại. Cast mới cùng SkillId chạy đúng một lần; init không double-start.
2. Các input truyền qua NgComponentOutlet đều có trong Angular metadata. Không còn cảnh báo NG0303 do bộ VFX mới.
3. Siba basic và empowered thấy đủ đoạn kết; Long Lê basic đủ mark/quay về. Budget ở x1/x2/x4 khớp sequence, không bị chia speed hai lần.
4. Pause/resume, đổi tốc độ giữa cast, skip và destroy không để timer tiếp tục sai hoặc ảnh hưởng cast sau.
5. Skill riêng không vô tình mount aura ultimate/basic chung. Fallback vẫn hoạt động với SkillId chưa biết.
6. Actor/target đúng khi bên trái/phải, nhiều mục tiêu, mục tiêu chết, resize/scale, hiệu ứng phản ứng khác nhau như heal/shield/né/chí mạng. Không có ghost target.
7. Event/result nghiệp vụ trước và sau không bị thay đổi bởi refactor presentation. Nếu cần thay timeline backend, kiểm tra tương thích replay và phase trigger riêng.
8. Chụp ảnh/clip trước–sau cho từng hero đã chỉnh ở các thời điểm chuẩn bị, đường bay, impact và kết thúc; nêu kỹ năng/biến thể/tốc độ. Xem chuyển động thực tế, không chỉ kiểm tra DOM có class.
9. Chạy build Angular và test liên quan. Nếu thay C#/SQL, build backend và chạy test phù hợp; SQL được kiểm tra trên DB tạm. Không tự chạy migration lên DB ứng dụng trong nhiệm vụ làm VFX này.
10. Kiểm chứng quy trình rollback trên bản sao/worktree thử nghiệm: khôi phục đúng snapshot, build được và không đụng file ngoài manifest. Nếu chỉ thử script ở dry-run thì phải ghi rõ chưa kiểm chứng khôi phục thực tế, không báo rollback đã hoàn tất.

Probe chẩn đoán trong báo cáo trước đang assert để tái hiện lỗi. Không dùng nguyên các assert “lỗi vẫn xảy ra” làm tiêu chí nghiệm thu; test mới phải kiểm tra hành vi đã được sửa.

## 9. Cách triển khai và nội dung bàn giao

- Thực hiện theo thứ tự: chụp snapshot/archive → sửa clock/contract/renderer → xác minh Siba, Long Lê, bác sĩ → nâng 5 Epic → nâng 6 Rare → hoàn thiện các bộ còn lại → kiểm tra/ghi tài liệu.
- Trong quá trình làm, báo ngắn gọn phần đã sửa, phát hiện mới và kết quả kiểm chứng. Không dừng ở bản kế hoạch hoặc mô tả CSS khi đã được yêu cầu triển khai toàn bộ.
- Theo cấu trúc repo, mỗi component/helper/model có file riêng, tách theo nhân vật/chức năng; tránh thêm một file switch hoặc dictionary string khổng lồ quản lý tất cả hành vi.
- Bàn giao bảng cho đủ 30 nhân vật: kỹ năng đã đổi, lỗi đã sửa, asset dùng mới/cũ, timeline/config bị tác động, kết quả kiểm thử, ảnh/clip minh chứng và phần còn hạn chế.
- Cung cấp link archive, manifest, README khôi phục, script dry-run/restore, SQL update/rollback nếu có và thứ tự deploy/refresh cache. Nêu rõ có cần rebuild GAME/UI, chạy SQL hoặc refresh template hay không.
- Không stage/commit hoặc ghi đè thay đổi đang có của người dùng. Không mở rộng sang cân bằng kỹ năng, quản lý tài khoản, UI ngoài trận hoặc tạo lại toàn bộ icon tĩnh trong nhiệm vụ này.

# Hết prompt refactor VFX

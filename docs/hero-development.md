# Nâng cấp nhanh và hoàn nguyên cấp độ

## Triển khai

1. Chạy [Migration_HeroDevelopment.sql](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_HeroDevelopment.sql) trên database GAME/HRK. Script tạo ba bảng, seed tỷ lệ hoàn 100%, phí 0 và có thể chạy lại mà không ghi đè config đã chỉnh.
2. Database cần có các procedure khóa giao dịch trong [Create_GameOperationProcedures.sql](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Create_GameOperationProcedures.sql), cấu hình nâng cấp theo phẩm chất và EXP theo cấp đã dùng trước đây.
3. Chạy [Publish_Language.sql](../Services/HRKLANGUAGE/Language.Infrastructure/Data/Scripts/Publish_Language.sql) trên database LANGUAGE để cập nhật bản dịch. Database mới có thể dùng Seed_Language.sql. Worker ngôn ngữ cập nhật Redis như luồng hiện tại.
4. Build/deploy GAME và UI cùng phiên bản: POST nâng cấp đã đổi từ `{ levels }` sang `{ requestId, targetLevel, previewToken }`; response chứa receipt và `hero`.

Không có script backfill chi phí tướng cũ. Cấp kiếm được bằng EXP không chứng minh người chơi đã trả vàng/đá. Chỉ khoản nâng cấp được ghi nhận từ khi triển khai mới đủ điều kiện hoàn. Không tự chạy migration trên database ứng dụng.

## Quy tắc

- +1/+5 được chặn ở cấp tối đa. Cấp đích phải hợp lệ. MAX tìm cấp đủ cả vàng và đá bằng binary search, không gọi API/tính lại toàn bộ graph cho từng cấp.
- Giá nhiều cấp là tổng giá từng bước theo config phẩm chất hiện có. Preview và command dùng chung kế hoạch.
- Nâng bằng tài nguyên giữ EXP hiện có; khi đạt trần EXP về 0, MaxExp=0.
- Hoàn nguyên: cấp 1, EXP 0; giữ sao, bonus tăng sao, AuraTier, trang bị/cường hóa, flags, vị trí trong mọi trận hình.
- Hoàn theo tổng SPEND chưa quyết toán; từng loại nhân tỷ lệ config và làm tròn xuống. Phí vàng trừ sau khoản hoàn nên có thể trả bằng vàng vừa được hoàn. EXP không quy đổi thành tài nguyên.
- Sau hoàn nguyên, toàn bộ đầu tư của chu kỳ đó được quyết toán, kể cả phần không được hoàn do tỷ lệ thấp hơn 100%. Chu kỳ tiếp theo không nhận lại phần này.
- Lực chiến hiện tại được tính lại; kỷ lục lực chiến cao nhất giữ nguyên.

## API và luồng xử lý

[PlayerHeroesController](../Services/HRKGAME/HRK.GAME/Controllers/PlayerHeroesController.cs) → Core CQRS → [HeroDevelopmentService](../Services/HRKGAME/GAME.Application/Services/HeroDevelopmentService.cs).

- GET `/api/player/heroes/{id}/upgrade-preview?levels=5`, `?targetLevel=20` hoặc `?maximum=true`.
- POST `/api/player/heroes/{id}/upgrade`: RequestId, TargetLevel, PreviewToken.
- GET `/api/player/heroes/{id}/reset-preview`.
- POST `/api/player/heroes/{id}/reset`: RequestId, PreviewToken.
- Ví dụ qua gateway: [HeroDevelopment.http](../Services/HRKGAME/HRK.GAME/HeroDevelopment.http).

GET chỉ đọc. Preview có tổng chi phí/hoàn/phí, số dư trước/sau, EXP, chỉ số đầy đủ và lực chiến trước/sau. Nhãn/thứ tự/đơn vị chỉ số lấy từ AttributeTypes; số phần trăm dùng percentage points, không tự nhân 100.

PreviewToken là SHA-256 của trạng thái liên quan, kết quả và cấu hình. Đây là fingerprint kiểm tra thay đổi, không phải quyền truy cập. API luôn kiểm tra tướng thuộc người gọi và tự tính lại, không tin số tiền client gửi. MAX chỉ gửi cấp đích đã thấy khi xác nhận; không tự tiêu thêm tài nguyên nhận được sau preview.

Hai command đánh dấu IPlayerPowerChangeCommand: pipeline tạo transaction, lấy player state lock trước nghiệp vụ; service lấy wallet row lock, kiểm tra idempotency và tính lại kế hoạch. Token khác trả conflict, UI tải lại preview, không tự xác nhận theo giá mới. Tướng, ví, lịch sử, quyết toán và projection lực chiến commit/rollback cùng transaction.

Unique `(PlayerId, RequestId)` chặn gửi lặp. RequestHash ràng buộc RequestId với tướng, loại thao tác, cấp đích và preview. Cùng ID khác nội dung bị từ chối. Retry hợp lệ trả receipt cũ cùng **chi tiết tướng hiện tại**, không thực hiện lại. Receipt lưu cấp/lực chiến và tài nguyên của giao dịch gốc, không lưu toàn bộ hero snapshot.

## Dữ liệu và code

- HRK_HeroResetConfigs: một dòng Id=1, bật/tắt, GoldRefundPercent, MaterialRefundPercent, GoldFee. Đọc bằng UOW để thay đổi config có hiệu lực ở request tiếp theo.
- HRK_PlayerHeroDevelopmentHistories: thao tác, RequestId/hash, cấp/EXP/lực chiến trước/sau, thời gian và SettledByHistoryId.
- HRK_PlayerHeroDevelopmentResources: mỗi tài nguyên một dòng; Kind SPEND, REFUND hoặc FEE. Không gộp nội dung chi tiêu vào JSON.
- [Planning](../Services/HRKGAME/GAME.Application/Services/HeroDevelopmentService.Planning.cs) tính trên bản sao tướng, giữ template cached tách khỏi entity tracked và cộng trang bị bằng calculator hiện có.
- [Execution](../Services/HRKGAME/GAME.Application/Services/HeroDevelopmentService.Execution.cs) thực hiện kế hoạch và ghi lịch sử qua UOW entities.
- [HeroDevelopmentComponent](../HrkUi/src/app/dcs-game/src/app/features/home/components/hero-management/hero-feature-tabs/hero-development.component.ts) nằm trong tab Nâng cấp, dùng PlayerHeroService/HrkApiService. SwitchMap bỏ preview cũ đến muộn; kết quả gồm receipt và thay đổi chỉ số. Khi mất kết nối/5xx, nút thử lại giữ nguyên RequestId.

Mapping Level của HeroLevelConfig dùng ValueGeneratedNever để khớp primary key cấp độ trong SQL hiện có, không phải identity.

## Kiểm chứng

Chạy HeroUpgradeCostsTests, HeroDevelopmentSqlTests với HRK_SUMMON_SQL_TESTS=1 (database LocalDB tạm), cùng các test pipeline/lực chiến/trang bị liên quan. Test migration thực thi DDL thật rồi chạy lại để kiểm tra không ghi đè tỷ lệ hoàn. Angular có HeroDevelopmentComponent specs cho preview đến muộn, cấp đích của MAX, xác nhận reset và retry RequestId.

# VFX playback và timeline trong database

## DB có lưu thời gian phase và có ảnh hưởng đến hiệu ứng không?

Có. Database HRK có hai bảng:

| Bảng | Dữ liệu chính | Vai trò |
|---|---|---|
| HRK_SkillAnimationConfigs | SkillId, AnimationKey, TotalDurationMs, DefaultPlaybackSpeed, IsActive | Tổng thời lượng normal cast và metadata animation |
| HRK_SkillTimelinePhases | SkillAnimationConfigId, PhaseCode, StartAtMs, DurationMs, TriggerEventType, DisplayOrder | Thời điểm bắt đầu, độ dài, thứ tự và event gắn với phase |

Kiểm tra chỉ đọc trên HRK local ngày 31/10/2026: **không có phase nào có StartAtMs + DurationMs vượt TotalDurationMs**. Thanh Thái vẫn giữ basic 2000ms/nộ 3200ms; các config mới như Siba/Long Lê chưa được migration v2 thêm vào DB đang dùng. Chi tiết truy vấn nằm ở [kết quả kiểm tra local](../.tmp/vfx-live-timeline-check.json).

Luồng sử dụng:

1. [GameTemplateCatalog](../Services/HRKGAME/GAME.Infrastructure/Templates/GameTemplateCatalog.cs) đọc các bảng trong cùng revision template và nối navigation giữa chúng.
2. [GameDtoMapper](../Services/HRKGAME/GAME.Application/Common/Mappings/GameDtoMapper.cs) đưa config và danh sách phase vào DTO skill.
3. [BattleCombatantMapper](../Services/HRKGAME/GAME.Application/Services/BattleCombatantMapper.cs) chuyển DTO thành BattleSkillAnimation của domain.
4. [BattleSimulationEngine](../Services/HRKGAME/GAME.Domain/Battle/BattleSimulationEngine.cs) tìm phase theo TriggerEventType hoặc phase mặc định để gán TimelineOffsetMs/PhaseCode cho event. IMPACT mặc định phát tác động tại StartAtMs + DurationMs; các phase khác dùng StartAtMs. TotalDurationMs còn được dùng cho SKILL_COMPLETED/TURN_END và một số event RECOVERY.
5. Một số handler riêng của Siba, Thanh Thái, Prime, v.v. **đã gán TimelineOffsetMs cụ thể**. Engine ưu tiên offset của event đó trước thời điểm suy ra từ DB. Vì vậy không thể giảm đồng loạt mọi DurationMs và cho rằng các handler này sẽ tự co lại.
6. [BattleEngineService](../HrkUi/src/app/dcs-game/src/app/core/services/battle-engine.service.ts) phát lại event theo offset server và truyền metadata/biến thể cường hóa cho [BattleVisualTimelineService](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/battle-visual-timeline.service.ts).

Đổi phase DB có thể thay đổi thời điểm hiện số HP/heal/buff, chuyển phase và kết thúc cast trong replay. Nó không tự thay công thức sát thương, lựa chọn mục tiêu hay chỉ số SPD. Các scene vẫn có chuyển động mỹ thuật được tác giả thiết kế riêng; không dùng việc kéo dài animation để tính lại kết quả chiến đấu.

## Các sửa đổi đã thực hiện

- Scene và hai renderer local có timer đã chuyển sang [SkillVfxPlayback](../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-vfx-playback.ts), đăng ký timer với clock chung. Pause/resume điều khiển cả callback chuyển phase; đổi tốc độ rebase các timer chưa chạy, kể cả khi đang pause. Reset trận không để trạng thái pause cũ làm treo trận mới.
- Mỗi cast khởi tạo một lần qua Angular binding thật. Phase idle sau khi hoàn tất hoặc input target thay đổi không làm phát lại cùng cast. Prime local không restart basic theo mỗi phase mới.
- Budget frontend lấy đủ thời lượng DB, phần kết của các phase, các event gán offset riêng và độ dài cần thiết của scene. Siba empowered giữ tối thiểu 3000ms ngay cả khi metadata normal là 2200ms. Host vẫn tôn trọng timing server và không cắt đoạn thu cánh/quay về.
- [Context/geometry helpers](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/skill-vfx-context.ts) chọn recipient theo event đúng cast/skill và loại tác động. Chiêu hỗn hợp tách enemy damage và ally shield; Long Lê chỉ đặt mèo ở người nhận CAT_COMPANION. Không tạo giả ba target khi chưa tìm được anchor.
- Query anchor trong đúng battlefield, đổi viewport pixels sang CSS pixels khi container có scale; observer/window resize cập nhật tọa độ và được dọn khi destroy. Điện liên hoàn giữ ID của target, nhận target đến muộn và không tìm recipient bằng khoảng cách giữa tọa độ nữa.
- Resolver trả `none` cho basic đã có scene riêng ở cả phía caster và target. Thanh Thái không chồng vệt chém trắng; nhận diện CAST viết hoa được hỗ trợ.
- Badge kháng/ATK/crit/SPD lấy stat modifier của đúng recipient thay vì số cố định. PANIC cần đúng effect và đúng target. Các nhãn đã có trong catalog ngôn ngữ, không cần thêm bản dịch mới cho các nhãn này.
- CSS basic mới theo visual speed; pause cũng áp dụng cho pseudo-element.

## Những scene đã bổ sung đạo cụ/chuyển động

[SkillSignatureVfxComponent](../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/skill-signature-vfx.component.ts) bổ sung lớp prop có thể dùng lại, giữ số node giới hạn theo recipient thật. Phần hình học dùng SVG/CSS, tái sử dụng ảnh Quốc Nhân có sẵn thay vì sinh thêm asset.

| Nhân vật | Lớp mới |
|---|---|
| Tiến Dũng Tổng Đài | Panel hội nghị, node và đường packet cong đến target |
| Quốc Nhân Giả Diện | Dư ảnh theo hình nhân vật, lưỡi cong và chuyển động đi/về |
| Cậu Vàng Mặt Lạnh | Chuông ngọc, dấu chân bay và dome có huy hiệu bàn chân |
| Trọng Chưa Nổ | Charge có thân/chốt/đèn cảnh báo và quỹ đạo ném parabol |
| Quang Vinh THCS | Khiên đỏ–kem với crest sách, động tác slam và barrier từng người |
| Nguyên Xàm Lớn | Găng quyền lực, động tác nện và dấu ấn hình học |
| Tiến Dũng Xuân | Bút/mực, nét cong lan ra và hoa mai nở tại mục tiêu |
| Văn Trọng Điện Vàng | Mascot tích điện và tiếp xúc điện tại recipient thật |
| Tường Long Cấp 3 | Chuông đồng có quai/clapper, động tác nâng–gõ và cộng hưởng |

Đã kiểm tra bản render riêng của các lớp prop tại [ảnh preview](../.tmp/vfx-signatures-preview.png). Preview dùng phase cố định, không phải screenshot của trận đấu đầy đủ; việc phối cảnh với tất cả sprite/HP/overlay trong trận thật vẫn cần đánh giá trực tiếp.

## Triển khai SQL

[Migration v2](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing.sql) chỉ INSERT config chưa có. Nó không sửa config/phase hiện hành, kể cả giá trị đã được admin tinh chỉnh hoặc config đang inactive. Phase chỉ được seed cho config vừa được tạo. Danh sách bổ sung có cả CHUAN_MEN_BASIC và HAI_BUG_SLASH.

Các seed Epic/Rare dùng default handler được canh điểm kết thúc IMPACT theo lần tiếp xúc đầu của scene. Tổng duration vẫn đủ cho phần kết. Các handler có offset riêng tiếp tục sở hữu timing của chúng; không thay công thức hoặc gán thêm sát thương để khớp mỹ thuật.

Hai bảng journal HRK_SkillTimelineMigrationConfigs / HRK_SkillTimelineMigrationPhases lưu snapshot chính xác những row do migration v2 tạo. [Rollback SQL](../Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_SkillAnimationTimeline_AddMissing_Rollback.sql) kiểm tra hai chiều toàn bộ config/phase, giữ khóa đọc đến khi xóa và chỉ hoàn tác row còn khớp journal. Admin sửa/thêm/xóa dữ liệu sau migration sẽ khiến rollback dừng toàn bộ; không tự xóa dữ liệu mới chỉnh.

Trình tự sau khi quyết định triển khai:

1. Chạy migration v2 trên HRK của môi trường cần triển khai. Lượt sửa source này **chưa chạy migration trên HRK đang dùng**.
2. Gọi `POST /api/game-config/templates/refresh` bằng tài khoản có quyền refresh template theo [controller hiện có](../Services/HRKGAME/HRK.GAME/Controllers/GameConfigController.cs). DB sửa trực tiếp có thể vẫn để cache giữ revision cũ nếu bỏ qua bước này.
3. Tải lại dữ liệu client/tạo trận mới, xác nhận metadata skill có config và phase mới. Replay cũ có thể mang metadata cũ nên frontend vẫn có fallback tương thích.
4. Nếu cần rollback, dùng đúng script v2 rồi refresh template cache lại.

Nếu đã từng chạy script v1 ghi đè config, v2 không thể tự suy ra dữ liệu cũ. Cần snapshot/backup DB tương ứng. Không dùng script v1 cũ để xóa theo danh sách SkillId.

## Khôi phục frontend

[Archive trước refactor](../HrkUi/legacy/skill-vfx/pre-refactor-20261031-033500/README.md) có 162 file gốc và manifest v2 quản lý 9 file mới. Script xác thực toàn bộ archive trước khi ghi, phát hiện xung đột sau refactor, backup phiên bản hiện hành và dọn các file mới khi restore. Dry-run là mặc định; không apply trên workspace chính trong lượt này.

Đã apply trong bản sao source biệt lập và build lại thành công. Bộ test bản cũ compile được, **124/128 pass; 4 test của Thanh Thái/Hải trong bản cũ còn fail**. Restore quay về đúng bytes trước refactor nên cũng quay về những vấn đề cũ đó; không sửa snapshot chỉ để làm xanh test. Bản đang được sửa có bộ kiểm chứng riêng bên dưới.

## Kiểm chứng và giới hạn

- Source mới: **158 test pass**, bao gồm VFX, clock, engine speed và các regression lifecycle/pause/metadata/target/recipient. [Log](../.tmp/vfx-fix-tests-final.log).
- Angular development build: thành công. [Log](../.tmp/vfx-fix-build-final.log).
- Script restore: **5 test an toàn pass**, chạy bằng `node --test HrkUi/legacy/skill-vfx/pre-refactor-20261031-033500/restore.test.mjs`. [Log](../.tmp/vfx-restore-tests.log).
- SQL migration/rollback: **13 kiểm tra pass** trên DB fixture mới, gồm giữ config/phase cũ, không thêm generic phase vào timeline cũ, idempotence, phase nằm trong budget, xung đột admin và rollback lặp. [Công cụ kiểm thử](../tools/testing/Test-SkillAnimationMigration.ps1) nhận connection qua biến môi trường HRK_GAME_SQL_TEST_CONNECTION hoặc tham số ConnectionString; chỉ tạo/xóa database có tên HRK_VfxMigrationTest_GUID. [Log](../.tmp/vfx-migration-test.log).
- Rollback source trong bản sao: [build](../.tmp/vfx-rollback-build.log), [kết quả test bản cũ](../.tmp/vfx-rollback-angular-tests.log).
- Từng gặp thiếu bộ nhớ khi chạy hai Angular compile cùng lúc; đã kiểm chứng lại tuần tự với NG_BUILD_MAX_WORKERS=1. Không dùng kết quả lượt OOM làm bằng chứng build.
- Chưa chạy toàn bộ hành trình game có đăng nhập/API thật hoặc quay video cả 30 hero. Preview prop và unit test không thay thế đánh giá mỹ thuật trong trận thực tế.

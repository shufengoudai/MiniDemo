-- ============================================================
-- MiniDemo 用データベース作成スクリプト (SQLite)
-- 注: アプリ起動時に自動作成されるので手動実行は不要
-- ============================================================

-- 通知書ヘッダテーブル
CREATE TABLE IF NOT EXISTS TMGR_NOTICE (
    NC_NOTICE         TEXT PRIMARY KEY,          -- 通知番号（PK）
    CD_NOTICE         TEXT NOT NULL,             -- 通知コード
    CT_SEND_TO        TEXT DEFAULT '01',         -- 送付先区分
    CD_SEND_TO_1      TEXT DEFAULT '',           -- 送付先コード1
    CD_SEND_TO_2      TEXT DEFAULT '',           -- 送付先コード2
    NM_SEND_TO        TEXT DEFAULT '',           -- 送付先名称
    AD_SEND_TO        TEXT DEFAULT '',           -- 送付先住所
    DT_SEND           TEXT DEFAULT '',           -- 送付日
    CT_PRINT_STATUS   TEXT DEFAULT '0',          -- 印刷ステータス (0:未/1:済)
    DT_PRINT          TEXT DEFAULT '',           -- 印刷日時
    CT_SEND_STATUS    TEXT DEFAULT '0',          -- 発送ステータス (0:未/1:済)
    DT_SEND_DONE      TEXT DEFAULT '',           -- 発送日時
    NT_REMARK         TEXT DEFAULT '',           -- 備考
    FL_DELETE         TEXT DEFAULT '0',          -- 削除フラグ
    DT_ENTRY          TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), -- 登録日時
    ID_ENTRY          TEXT DEFAULT '',           -- 登録者
    DT_UPDATE         TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), -- 更新日時
    ID_UPDATE         TEXT DEFAULT ''            -- 更新者
);

-- 通知書明細テーブル
CREATE TABLE IF NOT EXISTS TMGR_NOTICE_DTL (
    NC_NOTICE         TEXT NOT NULL,             -- 通知番号（PK/FK）
    NO_SEQ            INTEGER NOT NULL,          -- 行番号（PK）
    NM_ITEM           TEXT DEFAULT '',           -- 項目名
    QT_AMOUNT         REAL DEFAULT 0,            -- 数量
    CT_UNIT           TEXT DEFAULT '',            -- 単位
    NT_REMARK         TEXT DEFAULT '',            -- 備考
    PRIMARY KEY (NC_NOTICE, NO_SEQ),
    FOREIGN KEY (NC_NOTICE) REFERENCES TMGR_NOTICE (NC_NOTICE) ON DELETE CASCADE
);

-- サンプルデータ
INSERT INTO TMGR_NOTICE (NC_NOTICE, CD_NOTICE, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO, DT_SEND, ID_ENTRY, ID_UPDATE)
VALUES ('0000000001', 'R001', '01', 'C001', '山田商事株式会社', '東京都千代田区丸の内1-1-1', '2026-04-01', 'DEMO', 'DEMO');

INSERT INTO TMGR_NOTICE_DTL (NC_NOTICE, NO_SEQ, NM_ITEM, QT_AMOUNT, CT_UNIT)
VALUES ('0000000001', 1, '定期健診案内', 100, '通');
INSERT INTO TMGR_NOTICE_DTL (NC_NOTICE, NO_SEQ, NM_ITEM, QT_AMOUNT, CT_UNIT)
VALUES ('0000000001', 2, '結果報告書', 100, '通');

INSERT INTO TMGR_NOTICE (NC_NOTICE, CD_NOTICE, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO, DT_SEND, CT_PRINT_STATUS, ID_ENTRY, ID_UPDATE)
VALUES ('0000000002', 'R002', '02', 'P001', '鈴木製作所', '大阪府大阪市中央区本町2-2-2', '2026-04-05', '1', 'DEMO', 'DEMO');

INSERT INTO TMGR_NOTICE_DTL (NC_NOTICE, NO_SEQ, NM_ITEM, QT_AMOUNT, CT_UNIT)
VALUES ('0000000002', 1, '健康診断受診票', 50, '枚');

-- ============================================================
-- 発送単位テーブル
-- ============================================================

-- 発送単位ヘッダテーブル
CREATE TABLE IF NOT EXISTS TMGR_SO_OPERATION (
    NC_SO             TEXT PRIMARY KEY,          -- 発送単位ID（PK）
    NM_SO             TEXT DEFAULT '',           -- 発送単位名
    CT_SEND_TO        TEXT DEFAULT '01',         -- 送付先区分
    CD_SEND_TO_1      TEXT DEFAULT '',           -- 送付先コード1
    CD_SEND_TO_2      TEXT DEFAULT '',           -- 送付先コード2
    NM_SEND_TO        TEXT DEFAULT '',           -- 送付先名称
    AD_SEND_TO        TEXT DEFAULT '',           -- 送付先住所
    DT_SEND           TEXT DEFAULT '',           -- 発送日
    CT_PRINT_STATUS   TEXT DEFAULT '0',          -- 印刷ステータス (0:未/1:済)
    DT_PRINT          TEXT DEFAULT '',           -- 印刷日時
    CT_SEND_STATUS    TEXT DEFAULT '0',          -- 発送ステータス (0:未/1:済)
    DT_SEND_DONE      TEXT DEFAULT '',           -- 発送日時
    NT_REMARK         TEXT DEFAULT '',           -- 備考
    FL_DELETE         TEXT DEFAULT '0',          -- 削除フラグ
    DT_ENTRY          TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), -- 登録日時
    ID_ENTRY          TEXT DEFAULT '',           -- 登録者
    DT_UPDATE         TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), -- 更新日時
    ID_UPDATE         TEXT DEFAULT ''            -- 更新者
);

-- 発送単位明細テーブル
CREATE TABLE IF NOT EXISTS TMGR_SO_OPERATION_DTL (
    NC_SO             TEXT NOT NULL,             -- 発送単位ID（PK/FK）
    NO_SEQ            INTEGER NOT NULL,          -- 行番号（PK）
    NC_NOTICE         TEXT NOT NULL,             -- 通知番号
    NT_REMARK         TEXT DEFAULT '',           -- 備考
    PRIMARY KEY (NC_SO, NO_SEQ),
    FOREIGN KEY (NC_SO) REFERENCES TMGR_SO_OPERATION (NC_SO) ON DELETE CASCADE
);

-- 通知書テーブルに発送単位IDカラム追加（SQLite は ALTER TABLE ADD COLUMN 使用）
-- ALTER TABLE TMGR_NOTICE ADD COLUMN NC_SO TEXT DEFAULT '';

-- サンプル発送単位データ
INSERT INTO TMGR_SO_OPERATION (NC_SO, NM_SO, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO, DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS, FL_DELETE, ID_ENTRY, ID_UPDATE)
VALUES ('SO00000001', '発送単位_SO00000001', '01', 'P001', '鈴木製作所', '大阪府大阪市中央区本町2-2-2', '2026-04-05', '1', '1', '0', 'DEMO', 'DEMO');

INSERT INTO TMGR_SO_OPERATION (NC_SO, NM_SO, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO, DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS, FL_DELETE, ID_ENTRY, ID_UPDATE)
VALUES ('SO00000002', '発送単位_SO00000002', '01', 'T001', '田中運輸株式会社', '福岡県福岡市博多区博多駅前4-4-4', '2026-04-10', '1', '1', '0', 'DEMO', 'DEMO');

INSERT INTO TMGR_SO_OPERATION (NC_SO, NM_SO, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO, DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS, FL_DELETE, ID_ENTRY, ID_UPDATE)
VALUES ('SO00000003', '発送単位_SO00000003', '01', 'D002', '小林製薬株式会社', '長野県長野市大字長野6-6-6', '2026-04-15', '1', '0', '0', 'DEMO', 'DEMO');

INSERT INTO TMGR_SO_OPERATION_DTL (NC_SO, NO_SEQ, NC_NOTICE)
VALUES ('SO00000001', 1, '0000000002');
INSERT INTO TMGR_SO_OPERATION_DTL (NC_SO, NO_SEQ, NC_NOTICE)
VALUES ('SO00000002', 1, '0000000004');
INSERT INTO TMGR_SO_OPERATION_DTL (NC_SO, NO_SEQ, NC_NOTICE)
VALUES ('SO00000003', 1, '0000000007');

-- 通知書に発送単位IDを紐付け
UPDATE TMGR_NOTICE SET NC_SO = 'SO00000001' WHERE NC_NOTICE = '0000000002';
UPDATE TMGR_NOTICE SET NC_SO = 'SO00000002' WHERE NC_NOTICE = '0000000004';
UPDATE TMGR_NOTICE SET NC_SO = 'SO00000003' WHERE NC_NOTICE = '0000000007';

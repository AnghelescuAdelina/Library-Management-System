BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS "Users" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"EmailAddress"	TEXT,
	"Username"	TEXT,
	"Password"	TEXT,
	PRIMARY KEY("Id" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Books" (
	"BookID"	INTEGER NOT NULL UNIQUE,
	"Title"	TEXT,
	"Category"	TEXT,
	"Author"	TEXT,
	"Quantity"	INTEGER,
	PRIMARY KEY("BookID" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Lending" (
	"BookID"	INTEGER,
	"ReaderID"	INTEGER,
	"Status"	NUMERIC,
	FOREIGN KEY("BookID") REFERENCES "Books",
	FOREIGN KEY("ReaderID") REFERENCES "Users"("Id")
);
INSERT INTO "Users" VALUES (1,'admin@gmail.com','admin','admin');
INSERT INTO "Users" VALUES (2,'admin@gmail.com','admin','admin');
INSERT INTO "Users" VALUES (3,'','','');
INSERT INTO "Users" VALUES (4,'','','');
INSERT INTO "Users" VALUES (5,'','','');
INSERT INTO "Users" VALUES (6,'','','');
INSERT INTO "Users" VALUES (7,'adelina@gmail.com','Adelina','ade');
INSERT INTO "Users" VALUES (8,'jsvb','ada','ad');
INSERT INTO "Users" VALUES (9,'stefan@gmail.com','Stefan','stefan');
COMMIT;

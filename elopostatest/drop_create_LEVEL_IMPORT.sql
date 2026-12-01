USE [winpa]
GO

/****** Object:  Table [dbo].[IMPORT_LEVEL]    Script Date: 30/08/2017 15:19:27 ******/
DROP TABLE [dbo].[IMPORT_LEVEL]
GO

/****** Object:  Table [dbo].[IMPORT_LEVEL]    Script Date: 30/08/2017 15:19:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[IMPORT_LEVEL](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[IKTATOSZAM] [varchar](255) NULL,
	[OBJ_ID] [float] NULL,
	[ELO_OBJID] [bigint] NULL,
	[STAMP] [timestamp] NOT NULL,
	[KOLTSEG] [float] NULL,
	[RAGSZAM] [varchar](255) NULL,
	[KOLTSEGHELY_KOD] [varchar](255) NULL,
	[NEV] [varchar](100) NULL,
	[TELEPULES] [varchar](40) NULL,
	[CIM] [varchar](100) NULL,
	[IRSZ] [varchar](10) NULL,
	[SZOLGALTATASOK] [varchar](16) NULL,
	[ALLAPOT] [char](1) NULL,
	[RENDELTETESI_HELY] [varchar](255) NULL,
	[KULDEMENY_TIPUS] [varchar](255) NULL,
	[SULY] [int] NULL,
	[ORSZAG_NEV] [varchar](255) NULL,
	[ORSZAG_KOD] [varchar](3) NULL,
	[ID_USER] [int] NOT NULL,
	[UV_ERTEK] [int] NULL,
	[ERTEKNY] [int] NULL,
	[UGYFELAZONOSITO] [varchar](254) NULL,
	[KOZTERULET_JELLEG] [varchar](200) NULL,
	[HAZSZAM] [varchar](200) NULL,
	[EPULET] [varchar](200) NULL,
	[LEPCSOHAZ] [varchar](200) NULL,
	[EMELET] [varchar](200) NULL,
	[AJTO] [varchar](200) NULL,
	[POSTAFIOK] [varchar](200) NULL,
	[CÍM_ID] [varchar](200) NULL,
	[EPOST_EMAIL] [varchar](60) NULL,
	[EPOST_TEL] [varchar](20) NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO



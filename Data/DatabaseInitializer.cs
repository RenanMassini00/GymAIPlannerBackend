using Microsoft.EntityFrameworkCore;

namespace GymAI.Api.Data;

public static class DatabaseInitializer
{
    public static async Task EnsureTablesCreatedAsync(AppDbContext dbContext)
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS `Usuarios` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `Nome` varchar(200) NOT NULL,
                `Email` varchar(200) NOT NULL,
                `SenhaHash` varchar(255) NOT NULL,
                `Ativo` tinyint(1) NOT NULL DEFAULT 1,
                `CriadoEm` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                `AlteradoEm` datetime(6) NULL,
                PRIMARY KEY (`Id`),
                UNIQUE KEY `IX_Usuarios_Email` (`Email`)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS `PerfisAlunos` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `UsuarioId` int NOT NULL,
                `Objetivo` longtext NOT NULL,
                `NivelExperiencia` longtext NOT NULL,
                `PesoAtual` decimal(10,2) NOT NULL,
                `Altura` decimal(10,2) NOT NULL,
                `FrequenciaSemanal` int NOT NULL,
                `TempoPorTreinoMinutos` int NOT NULL,
                `PossuiLesao` tinyint(1) NOT NULL,
                `DescricaoLesao` longtext NULL,
                `EquipamentosDisponiveis` longtext NULL,
                `Observacoes` longtext NULL,
                `Ativo` tinyint(1) NOT NULL DEFAULT 1,
                `CriadoEm` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                `AlteradoEm` datetime(6) NULL,
                PRIMARY KEY (`Id`),
                UNIQUE KEY `IX_PerfisAlunos_UsuarioId` (`UsuarioId`),
                CONSTRAINT `FK_PerfisAlunos_Usuarios_UsuarioId`
                    FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS `Treinos` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `UsuarioId` int NOT NULL,
                `Nome` longtext NOT NULL,
                `Objetivo` longtext NOT NULL,
                `Descricao` longtext NOT NULL,
                `GeradoPorIa` tinyint(1) NOT NULL DEFAULT 1,
                `PromptUtilizado` longtext NULL,
                `Ativo` tinyint(1) NOT NULL DEFAULT 1,
                `CriadoEm` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                `AlteradoEm` datetime(6) NULL,
                PRIMARY KEY (`Id`),
                KEY `IX_Treinos_UsuarioId` (`UsuarioId`),
                CONSTRAINT `FK_Treinos_Usuarios_UsuarioId`
                    FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS `TreinosDias` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `TreinoId` int NOT NULL,
                `DiaSemana` longtext NOT NULL,
                `Nome` longtext NOT NULL,
                `FocoMuscular` longtext NOT NULL,
                `Observacao` longtext NULL,
                `Ativo` tinyint(1) NOT NULL DEFAULT 1,
                `CriadoEm` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                `AlteradoEm` datetime(6) NULL,
                PRIMARY KEY (`Id`),
                KEY `IX_TreinosDias_TreinoId` (`TreinoId`),
                CONSTRAINT `FK_TreinosDias_Treinos_TreinoId`
                    FOREIGN KEY (`TreinoId`) REFERENCES `Treinos` (`Id`) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS `TreinosExercicios` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `TreinoDiaId` int NOT NULL,
                `NomeExercicio` longtext NOT NULL,
                `Series` longtext NOT NULL,
                `Repeticoes` longtext NOT NULL,
                `CargaSugerida` longtext NULL,
                `TempoDescanso` longtext NOT NULL,
                `Observacao` longtext NULL,
                `Ordem` int NOT NULL,
                `Ativo` tinyint(1) NOT NULL DEFAULT 1,
                `CriadoEm` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                `AlteradoEm` datetime(6) NULL,
                PRIMARY KEY (`Id`),
                KEY `IX_TreinosExercicios_TreinoDiaId` (`TreinoDiaId`),
                CONSTRAINT `FK_TreinosExercicios_TreinosDias_TreinoDiaId`
                    FOREIGN KEY (`TreinoDiaId`) REFERENCES `TreinosDias` (`Id`) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """);
    }
}

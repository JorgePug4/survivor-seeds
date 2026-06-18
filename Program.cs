// See https://aka.ms/new-console-template for more information

using SurvivorSeeds;
using SurvivorSeeds.Interfaces;


 ICreateMatches cmSql = new CreateMatchesNoSql();

// CreateMatchesSql cmSql = new();
    cmSql.CrearPartidas();

CreateWeeks.Create();
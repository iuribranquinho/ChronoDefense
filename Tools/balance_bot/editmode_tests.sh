#!/bin/bash
# Roda os testes EditMode do jogo FORA do Unity (mono), com o NUnit mínimo (nunitshim.cs) e os stubs do robô.
# Uso:  ./editmode_tests.sh            → todos
#       ./editmode_tests.sh FlowField  → só as classes cujo nome contém o texto
# Ficam de fora: CameraRigTests e ModelImportTests (precisam da Unity de verdade) e os PlayMode.
# Diferenças conhecidas fora do Unity (não são bugs do jogo):
#  - CombatSimulationTests.FreePlacement_ReusesEmptySpots_ZeroGc: o mono conta ~24 B do próprio laço de teste
#  - MvpDataTests.Level10_MatchesGddTable: o build troca as tuplas por System.Tuple (o mcs não aceita a sintaxe)
set -e
cd "$(dirname "$0")"
bash ./build_and_run.sh skills > /dev/null   # gera build/ (fontes ajustadas para o mcs)
A=../../Assets/_ChronoDefense/Scripts
T=../../Assets/_ChronoDefense/Tests/EditMode
sed 's/where T : unmanaged/where T : struct/' $A/Core/ShopCatalog.cs > build/ShopCatalog.cs.txt
FILES="rtcore.cs rtunity.cs rteditor.cs build/gen.cs $(ls $A/Editor/MvpDataGenerator.Era*.cs) build/pool.cs $(ls build/*.cs | grep -v 'build/gen.cs\|build/pool.cs')"
TESTS=$(ls $T/*.cs | grep -v 'CameraRigTests\|ModelImportTests')
mcs -langversion:experimental -nowarn:0168,0169,0219,0414,0649,0162,0105,0618 -out:build/editmode.exe \
    $FILES build/ShopCatalog.cs.txt nunitshim.cs $TESTS
mono build/editmode.exe "$@"

#!/bin/bash
# Robô de balanceamento do Chrono Defense — roda a SIMULAÇÃO REAL do jogo (Systems/Data/Core) fora do Unity, no mono.
# Uso:  ./build_and_run.sh [primeira_fase] [última_fase] [passo] [v]
#       ./build_and_run.sh 1 200          → joga as 200 fases e imprime vitória/vidas/o que vazou
#       ./build_and_run.sh 185 185 1 v    → uma fase, com o detalhe de cada onda (ouro, vidas, torres)
#       ./build_and_run.sh skills          → testes das 7 habilidades de herói
# Requer mono (mcs). As Unity são substituídas por rtcore.cs/rtunity.cs/rteditor.cs (versões funcionais mínimas).
set -e
cd "$(dirname "$0")"
A=../../Assets/_ChronoDefense/Scripts
SRC="$A/Data/*.cs $A/Systems/*.cs $A/Core/StructPool.cs $A/Core/MatchSave.cs $A/Core/PlayerProfile.cs $A/Core/ProgressionRules.cs $A/Core/HeroRoster.cs $A/Core/Achievements.cs $A/Core/DailyChallenge.cs $A/Core/GameSession.cs $A/Core/DemoBuilder.cs $A/Core/ReleaseScope.cs"
mkdir -p build
# o mcs não aceita tuplas nomeadas em arrays estáticos: troca só para compilar aqui (o arquivo do projeto não muda)
python3 - "$A/Editor/MvpDataGenerator.cs" build/gen.cs <<'PY'
import re,sys
s=open(sys.argv[1],encoding='utf-8').read()
s=s.replace('(E type, int count)[][] Level10Waves','System.Tuple<E,int>[][] Level10Waves')
s=re.sub(r'new\[\] \{ ((?:\(E\.\w+, \d+\)(?:, )?)+) \}', lambda m: 'new[] { '+re.sub(r'\((E\.\w+), (\d+)\)', r'System.Tuple.Create(\1, \2)', m.group(1))+' }', s)
s=s.replace('src[g].type','src[g].Item1').replace('src[g].count','src[g].Item2')
open(sys.argv[2],'w',encoding='utf-8').write(s)
PY
# ObjectPoolManager: só a parte sem MonoBehaviour
python3 - "$A/Core/ObjectPoolManager.cs" build/pool.cs <<'PY'
import sys
s=open(sys.argv[1],encoding='utf-8').read(); i=s.index('    public sealed class ObjectPoolManager'); open(sys.argv[2],'w',encoding='utf-8').write(s[:i]+'}\n')
PY
for f in $SRC; do sed 's/where T : unmanaged/where T : struct/' "$f" > "build/$(basename $f)"; done
FILES="rtcore.cs rtunity.cs rteditor.cs build/gen.cs $(ls $A/Editor/MvpDataGenerator.Era*.cs) build/pool.cs $(ls build/*.cs | grep -v 'build/gen.cs\|build/pool.cs')"
W="-nowarn:0168,0169,0219,0414,0649,0162,0105,0618"
if [ "$1" == "skills" ]; then
  mcs -langversion:experimental $W -out:build/skills.exe $FILES skilltests.cs && mono build/skills.exe
else
  mcs -langversion:experimental $W -out:build/bot.exe $FILES bot.cs && mono build/bot.exe "$@"
fi

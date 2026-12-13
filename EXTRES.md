# Funcionalitats extra (menú "Eines avançades")

Totes les funcionalitats extra s'obren des del menú **Eines avançades** de la finestra principal.

| Opció del menú | Què fa |
|---|---|
| Predicció de conflictes | Taula amb cada parella de vols que tindrà conflicte: minut en què comença, distància mínima i minut en què estan més a prop. Al mapa, una creu marca on passarà cada conflicte. |
| Gràfica distància-temps | Corba de la distància entre dos vols al llarg del temps, amb la línia de la distància de seguretat. El tros en conflicte surt en vermell. |
| Tempestes | Es posen tempestes (fixes o que es mouen) clicant al mapa. Diu quins vols hi entraran i a quin minut, i proposa velocitats per esquivar-les. La barra de temps (i el botó Reproduir) mostra on seran els avions i les tempestes a cada minut. |
| Crear vols clicant al mapa | Primer clic = origen, segon clic = destí. La companyia es tria de la base de dades. |
| Avisar les companyies per correu | Per a cada companyia amb vols amb la velocitat canviada, prepara el correu i l'obre amb el programa de correu de l'ordinador. |

## On és el codi

**Tot el codi extra és a les carpetes `Extres`:**

- `ClassLibrary1/Extres/`: classes de càlcul
  - `TrajectoriaPrevista`: on serà un avió o una tempesta a cada minut.
  - `ConflictePrevist`: quan comença un conflicte i distància mínima (mateixa matemàtica que `ConflictoFuturo`).
  - `PrediccioConflictes`: llista de conflictes ordenada pel minut d'inici.
  - `Tempesta` i `ListaTempestes`: tempestes, vols que hi entren i cerca de velocitat.
  - `AvisosCompanyies`: text dels correus.
- `WinFormsApp4/Extres/`: finestres (`Extra_...`) i `Extra_Mapa` (dibuixa la quadrícula, les rutes i els avions dels mapes).

**Només hi ha tres llocs de la versió 3 que s'han tocat:**

1. `WinFormsApp4/Programa_principal.cs`: el bloc final, entre `FUNCIONALITATS EXTRA` i `FI FUNCIONALITATS EXTRA`.
2. `WinFormsApp4/Programa_principal.Designer.cs`: les opcions del menú `menuExtres` / `menuExtra...` i l'amplada de la finestra (de 667 a 840).
3. `ClassLibrary1/FlightLib.csproj`: el bloc `<!-- Funcionalitats extra -->` amb els fitxers de `Extres`.

El codi extra fa servir mètodes de la V3 (`ConflictoFuturo`, `HayCambiosVelocidad`, `GestionCompanias`...), però no en modifica cap.

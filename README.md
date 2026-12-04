# Projet Intelligent 2026 - Session 5 - Projet final du cours d'IA

Par Cédric Simard

---

- [FICHE 0 - Projet INSPIRANT](<doc/FICHE 0 - Projet INSPIRANT.md>)

- [FICHE 1 - Formulation de mon projet](<doc/FICHE 1 - Formulation de mon projet.md>)

- [FICHE 2 - Sources des données & Univers de simulation](<doc/FICHE 2 - Sources des données & Univers de simulation>)

- DATA AUGMENTATION AJNEGSRIJHONWAJKJIHGRSBJKFNWAIOHUEFGNJKMWDIJOAHENGSJFKAIWJESGRNHJG IJEGNJ IJA FNSGRJHJNSIJA EKGRSBHUEFIJLKEFNSJGRKBHUHSEFIOJFLKENGJRBEFIJALKWFEG
  maybe or not

Behavior Parameters

| Property        | Value                |
| --------------- | -------------------- |
| Behavior Name   | Fih                  |
| Behavior Type   | Default              |
| Model           | None                 |
| Behavior        | 3 continuous actions |
| Space Size      | 20                   |
| Stacked Vectors | 1                    |

Decision Requester

| Property                       | Value   |
| ------------------------------ | ------- |
| Decision Period                | 1       |
| Decision Step                  | 0       |
| Take Actions Between Decisions | Enabled |

pour l'entrainement garder ouvert `conda activate fih-ml`

`unity/Packages/manifest.json`
`"com.unity.ml-agents"`

```text
intelligence-projet-intelligent-2026/
└── unity/
    └── miniconda/
        └── fih_training.yaml
```

```bash
# dans console anaconda...
conda activate fih-ml
cd "C:\Users\cedri\Documents\GitHub\intelligence-projet-intelligent-2026\unity\miniconda"
mlagents-learn fih.yaml --run-id=fih_test
mlagents-learn fih.yaml --run-id=fih-demo1 --time-scale=2
```

```bash
conda activate fih-ml
cd "C:\Users\cedri\Documents\GitHub\intelligence-projet-intelligent-2026\unity\miniconda\results"
tensorboard --logdir .
```

http://localhost:6006

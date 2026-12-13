<img width="4080" height="2321" alt="IMG_20261213_020042" src="https://github.com/user-attachments/assets/078172b8-c445-4cc0-a59a-ce9faf2a1286" />
# calculateur_sous_reseau

apprentissage C# et IPv4 via ce petit projet

# IPv4

*10/12/2026*

- 32 bits : 4 bloc de 8 bits -> 4 octets
- 1 octet -> poids :  128  64  32  16  8  4  2  1  ex : 11100000 -> 128 + 64 +32 = 224

- préfixe : /24 = bits de réseau de gauche à droite, le reste c'est les bits de machines -> 11111111.11111111.11111111.00000000 - 255.255.255.0
  - sur le dernier octet -> 0  128  192(128 + 64)  224(128 + 64 + 32)  240  248  252  254  255 de 0 à 8

## nombre d'hôtes : 2^(32 - préfixe) - 2
- 32 = bits
- préfixe = /
- 32 - préfixe = nombre bits pour les hôtes
- 2^(32 - préfixe) = nombre total d'adresses dispo
- et - 2 = adresse réseau + broadcast (réservés)


# C#

*10/12/2026*

## résumé :
- avec un préfixe, vérification de la validité, fonctions calculent :
  - NombreHotes -> nb machines possibles
  - Puissance2 -> boucle pour 2^
  - BitsDansOctet -> bits à 1 dans les 4 octets
  - ValeurOctet -> passe le nb de bits en vrai valeurs 11111111 -> 255


- => masque + nb hôtes pour n'importe quel / sauf /0 /31 et /32
  - 32 = 2^0 = 1
  - 31 = 2^1 = 2
  - 0 = 2^32 = 4 294 967 296
 
## mon shema pour comprendre :
<img width="4080" height="2321" alt="IMG_20261213_020042" src="https://github.com/user-attachments/assets/3b594cf1-11ee-4900-a792-91c9b50f836c" />





export class CrosswordData {
  columns: number = 0;
  rows: number = 0;
  // C# char[][] -> v JSON pole polí stringů (každý string by měl mít délku 1)
  crosswordMatrix: string[][] = [];
  words: string[] = [];
}

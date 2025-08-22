export enum SolvedWordDirectionEnum {
  LeftHorizontal,
  RightHorizontal,
  TopVertical,
  BottomVertical,
  LeftTopDiagonal,
  RightBottomDiagonal,
  RightTopDiagonal,
  LeftBottomDiagonal,
}

export interface SolvedCharacterData {
  row: number;
  column: number;
  character: string; // 1 znak
}

export interface SolvedWordData {
  word: string;
  matrixLength: number;
  startColumn: number;
  startRow: number;
  // C# nullable enum -> v TS volitelná vlastnost
  directionEnum?: SolvedWordDirectionEnum | null;
}

export interface SolvedCrosswordData {
  solvedWords: SolvedWordData[];
  solvedCharacters: SolvedCharacterData[];
}

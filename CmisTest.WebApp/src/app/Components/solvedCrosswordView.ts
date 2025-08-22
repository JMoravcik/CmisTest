import { Component, input } from '@angular/core';
import { SolvedCrosswordData, SolvedWordDirectionEnum } from '../models/solvedCrosswordData';
import { CrosswordData } from '../models/crosswordData';

@Component({
  selector: 'solved-crossword',
  templateUrl: './solvedCrosswordView.ts.html',
  standalone: true,
  styleUrl: './solvedCrosswordView.ts.css',
})
export class SolvedCrosswordView {
  crosswordData = input.required<CrosswordData>();
  solvedCrossword = input.required<SolvedCrosswordData>()
  fieldWidth: number = 50;
  fieldHeight: number = 50;

  getX = (column: number): number => column * this.fieldWidth;

  getY = (row: number): number => row * this.fieldHeight;

  getTextX = (column: number): number => column * this.fieldWidth + this.fieldWidth / 4;

  getTextY = (row: number): number => row * this.fieldHeight + this.fieldHeight / 1.5;

  getWidth = () => this.crosswordData().columns * this.fieldWidth;

  getHeight = () => this.crosswordData().rows * this.fieldHeight;

  getViewBox = () => `0 0 ${this.getWidth()} ${this.getHeight()}`;

  *getWordPaths(): Iterable<string> {
    var solvedWords = this.solvedCrossword().solvedWords;
    for (var i = 0; i < solvedWords.length; i++) {
      let solvedWord = solvedWords[i];
      switch (solvedWord.directionEnum) {
        case SolvedWordDirectionEnum.LeftHorizontal:
          yield this.horizontalWordPath(solvedWord.startColumn, solvedWord.startRow, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.TopVertical:
          yield this.verticalWordPath(solvedWord.startColumn, solvedWord.startRow, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.LeftTopDiagonal:
          yield this.leftDiagonalWordPath(solvedWord.startColumn, solvedWord.startRow, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.RightTopDiagonal:
          yield this.rightDiagonalWordPath(solvedWord.startColumn, solvedWord.startRow, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.RightHorizontal:
          yield this.horizontalWordPath(solvedWord.startColumn - solvedWord.matrixLength + 1, solvedWord.startRow, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.BottomVertical:
          yield this.verticalWordPath(solvedWord.startColumn, solvedWord.startRow - solvedWord.matrixLength + 1, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.RightBottomDiagonal:
          yield this.leftDiagonalWordPath(solvedWord.startColumn - solvedWord.matrixLength + 1, solvedWord.startRow - solvedWord.matrixLength + 1, solvedWord.matrixLength);
          break;
        case SolvedWordDirectionEnum.LeftBottomDiagonal:
          yield this.rightDiagonalWordPath(solvedWord.startColumn + solvedWord.matrixLength - 1, solvedWord.startRow - solvedWord.matrixLength + 1, solvedWord.matrixLength);
          break;
      }
    }
  }

  getSolvedString(): string {
    var result = "";
    var solvedCharacters = this.solvedCrossword().solvedCharacters;
    for (var i = 0; i < solvedCharacters.length; i++) {
      result += solvedCharacters[i].character;
    }
    return result;
  }

  *getSolvedCharacters(): Iterable<string> {
    var solvedCharacters = this.solvedCrossword().solvedCharacters;
    for (var i = 0; i < solvedCharacters.length; i++) {
      let solvedCharacter = solvedCharacters[i];
      yield this.horizontalWordPath(solvedCharacter.column, solvedCharacter.row, 1);
    }
  }

  horizontalWordPath(startColumn: number, startRow: number, length: number): string {
    let endColumn = startColumn + length;

    let points = [
      `${startColumn * this.fieldWidth + 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //M115 105
      `${endColumn * this.fieldWidth - 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`,   //    L185 105
      `${endColumn * this.fieldWidth - 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 3 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 195 115
      `${endColumn * this.fieldWidth - 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 7 / 10 * this.fieldHeight}`,   //    L195 135
      `${endColumn * this.fieldWidth - 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 9 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 185 145
      `${startColumn * this.fieldWidth + 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 9 / 10 * this.fieldHeight}`, //    L115 145
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 7 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 105 135
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 3 / 10 * this.fieldHeight}`, //    L105 115
      `${startColumn * this.fieldWidth + 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 115 105
    ]
    return `M${points[0]}
    L${points[1]}
    A10 10 0 0 1 ${points[2]}
    L${points[3]}
    A10 10 0 0 1 ${points[4]}
    L${points[5]}
    A10 10 0 0 1 ${points[6]}
    L${points[7]}
    A10 10 0 0 1 ${points[8]}
    Z`
  }

  verticalWordPath(startColumn: number, startRow: number, length: number): string {
    let endRow = startRow + length;

    let points = [
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 3 / 10 * this.fieldHeight}`, //M115 105
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 3 / 10 * this.fieldHeight}`,   //    L185 105
      `${startColumn * this.fieldWidth + 3 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 195 115
      `${startColumn * this.fieldWidth + 7 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //    L195 135
      `${startColumn * this.fieldWidth + 9 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 3 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 185 145
      `${startColumn * this.fieldWidth + 9 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 3 / 10 * this.fieldHeight}`, //    L115 145
      `${startColumn * this.fieldWidth + 7 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 105 135
      `${startColumn * this.fieldWidth + 3 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //    L105 115
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 3 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 115 105
    ]
    return `M${points[0]}
    L${points[1]}
    A10 10 0 0 0 ${points[2]}
    L${points[3]}
    A10 10 0 0 0 ${points[4]}
    L${points[5]}
    A10 10 0 0 0 ${points[6]}
    L${points[7]}
    A10 10 0 0 0 ${points[8]}
    Z`
  }

  leftDiagonalWordPath(startColumn: number, startRow: number, length: number): string {
    let endRow = startRow + length;
    let endColumn = startColumn + length;

    let points = [
      `${startColumn * this.fieldWidth + 6 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //M130 105
      `${endColumn * this.fieldWidth - 1 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 6 / 10 * this.fieldHeight}`,   //    L195 170
      `${endColumn * this.fieldWidth - 1 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 4 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 195 180
      `${endColumn * this.fieldWidth - 4 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //    L180 195
      `${endColumn * this.fieldWidth - 6 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //    A10 10 0 0 1 170 195
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 6 / 10 * this.fieldHeight}`, //    L105 130
      `${startColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 4 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 105 120
      `${startColumn * this.fieldWidth + 4 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //    L120 105
      `${startColumn * this.fieldWidth + 6 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //    A10 10 0 0 1 130 105
    ]
    return `M${points[0]}
    L${points[1]}
    A10 10 0 0 1 ${points[2]}
    L${points[3]}
    A10 10 0 0 1 ${points[4]}
    L${points[5]}
    A10 10 0 0 1 ${points[6]}
    L${points[7]}
    A10 10 0 0 1 ${points[8]}
    Z`
  }

  rightDiagonalWordPath(startColumn: number, startRow: number, length: number): string {
    let endRow = startRow + length;
    let endColumn = startColumn - length + 1;

    let points = [
      `${startColumn * this.fieldWidth + 4 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //M120 105
      `${endColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 6 / 10 * this.fieldHeight}`,   //  L55 170
      `${endColumn * this.fieldWidth + 1 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 4 / 10 * this.fieldHeight}`,   //  A10 10 0 0 0 55 180
      `${endColumn * this.fieldWidth + 4 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //  L70 195
      `${endColumn * this.fieldWidth + 6 / 10 * this.fieldWidth} ${endRow * this.fieldHeight - 1 / 10 * this.fieldHeight}`,   //  A10 10 0 0 0 80 195
      `${startColumn * this.fieldWidth + 9 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 6 / 10 * this.fieldHeight}`, //L145 130
      `${startColumn * this.fieldWidth + 9 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 4 / 10 * this.fieldHeight}`, //A10 10 0 0 0 145 120
      `${startColumn * this.fieldWidth + 6 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //L130 105
      `${startColumn * this.fieldWidth + 4 / 10 * this.fieldWidth} ${startRow * this.fieldHeight + 1 / 10 * this.fieldHeight}`, //A10 10 0 0 0 120 105
    ]
    return `M${points[0]}
    L${points[1]}
    A10 10 0 0 0 ${points[2]}
    L${points[3]}
    A10 10 0 0 0 ${points[4]}
    L${points[5]}
    A10 10 0 0 0 ${points[6]}
    L${points[7]}
    A10 10 0 0 0 ${points[8]}
    Z`
  }


}

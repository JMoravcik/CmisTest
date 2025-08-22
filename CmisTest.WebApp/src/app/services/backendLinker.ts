// backendLinker.ts
// Service for linking frontend to backend API endpoints

import { Injectable } from "@angular/core";
import type { CrosswordData } from "../models/crosswordData";
import type { SolvedCrosswordData } from "../models/solvedCrosswordData";
import { HttpClient } from '@angular/common/http';
import { Observable } from "rxjs";

const API_BASE_URL = '/api';

@Injectable({
  providedIn: 'root'
})
export class BackendLinker {
  constructor(private http: HttpClient) {

  }

  public solve(crosswordData: CrosswordData): Observable<SolvedCrosswordData> {
    return this.http.post<SolvedCrosswordData>('/api/solve', crosswordData);
  }

  // Add more HTTP methods as needed (put, delete, etc.)
}

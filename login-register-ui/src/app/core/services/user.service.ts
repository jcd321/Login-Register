import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PagedResult } from '../models/paged-result.model';
import { UserDto } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5012/api/users';

  getPagedUsers(params: {
    pageNumber: number;
    pageSize: number;
    searchTerm?: string;
    roleFilter?: string;
    sortBy?: string;
    sortOrder?: 'asc' | 'desc';
  }): Observable<PagedResult<UserDto>> {
    let httpParams = new HttpParams()
      .set('pageNumber', params.pageNumber.toString())
      .set('pageSize', params.pageSize.toString());

    if (params.searchTerm) {
      httpParams = httpParams.set('searchTerm', params.searchTerm);
    }
    if (params.roleFilter) {
      httpParams = httpParams.set('roleFilter', params.roleFilter);
    }
    if (params.sortBy) {
      httpParams = httpParams.set('sortBy', params.sortBy);
    }
    if (params.sortOrder) {
      httpParams = httpParams.set('sortOrder', params.sortOrder);
    }

    return this.http.get<PagedResult<UserDto>>(this.apiUrl, { params: httpParams });
  }
}

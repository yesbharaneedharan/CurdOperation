import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ActivatedRoute } from '@angular/router';


@Injectable({
  providedIn: 'root',
})
export class User {

apiUrl = 'https://localhost:7197/api/User';

  constructor(private http: HttpClient, private route: ActivatedRoute) { }


   login(name: string, pass: string) {
    let data = {
      username: name,
      password: pass
    }

    return this.http.post('https://localhost:7197/api/login', data);
  }

  getAll(): Observable<any> {
    return this.http.get(this.apiUrl);
  }

  getById(id:number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  add(data:any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  update(id:number,data:any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  delete(id:number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  saveToken(token: string) {
    localStorage.setItem('token', token);
  }

  getToken() {
    return localStorage.getItem('token');
  }

}

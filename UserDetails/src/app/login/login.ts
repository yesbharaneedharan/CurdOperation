import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { User } from '../services/user';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, Subject } from 'rxjs';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})


export class Login {

  constructor(private router: Router, private auth: User) { }


  Message = '';
  loginData = { name: '', pass: '', auth: '' };
  login() {
    if (this.loginData.name != '' && this.loginData.pass != '') {
      this.auth.login(this.loginData.name, this.loginData.pass).subscribe((res: any) => {
        console.log('sucess:', res);
        this.auth.saveToken(res.token);
        this.router.navigate(['/employees']);
      }, (err: any) => {
        console.log('Error:', err);
      })
    }
    else
      this.Message = "Failed";
  }
}

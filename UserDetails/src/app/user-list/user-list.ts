import { Component } from '@angular/core';
import { User } from '../services/user';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-user-list',
  standalone : true,
  imports: [CommonModule,RouterLink],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList {

  employees:any[]=[];

  constructor(
    private service:User,
    private router:Router,
    private cd: ChangeDetectorRef
  ){}

  ngOnInit(){
    this.loadData();
   
  }

  loadData(){
    this.service.getAll().subscribe(res=>{
      this.employees=res;
      this.cd.detectChanges();
    });
  }

  edit(id:number){
    this.router.navigate(['/edit',id]);
  }

  delete(id:number){
    if(confirm('Delete Record?')){
      this.service.delete(id).subscribe(()=>{
        this.loadData();
        this.cd.detectChanges();
      });
    }
  }
}
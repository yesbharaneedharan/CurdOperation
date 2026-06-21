import { Component } from '@angular/core';
import { ActivatedRoute,Router } from '@angular/router';
import { User } from '../services/user';
import { FormsModule } from '@angular/forms';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-user-edit',
  imports: [FormsModule ],
  templateUrl: './user-edit.html',
  styleUrl: './user-edit.css',
})
export class UserEdit {

employee:any={};

constructor(
private route:ActivatedRoute,
private service:User,
private router:Router,
private cd: ChangeDetectorRef
){}

ngOnInit(){

let id=Number(this.route.snapshot.paramMap.get('id'));

this.service.getById(id)
.subscribe(res=>{
this.employee=res;
this.cd.detectChanges();
});
}

update(){

this.service.update(this.employee.id,this.employee)
.subscribe(()=>{
this.router.navigate(['/employees']);
});
this.router.navigate(['/employees']);
}


}

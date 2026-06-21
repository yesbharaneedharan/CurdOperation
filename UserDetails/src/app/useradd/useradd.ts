import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { User } from '../services/user';
import { Router } from '@angular/router';

@Component({
  selector: 'app-useradd',
  imports: [FormsModule],
  templateUrl: './useradd.html',
  styleUrl: './useradd.css',
})
export class Useradd {

employee:any={
name:'',
age:'',
city:'',
state:'',
pincode:''
};

constructor(
private service:User,
private router:Router
){}

save(){

this.service.add(this.employee)
.subscribe(()=>{

alert('Saved Successfully');

this.router.navigate(['/employees']);

});
this.router.navigate(['/employees']);
}


}

import { Routes } from '@angular/router';
import { UserList } from './user-list/user-list';
import { UserEdit } from './user-edit/user-edit';
import { Useradd } from './useradd/useradd';
import { Login } from './login/login';

export const routes: Routes = [
 { path: '', component: Login },
 { path: 'edit/:id', component: UserEdit },
 { path: 'employees', component:UserList},
 { path: 'add', component:Useradd}
];

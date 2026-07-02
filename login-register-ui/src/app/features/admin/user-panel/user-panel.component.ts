import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { UserService } from '../../../core/services/user.service';
import { AuthService } from '../../../core/services/auth.service';
import { UserDto } from '../../../core/models/user.model';

@Component({
  selector: 'app-user-panel',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './user-panel.component.html',
  styleUrl: './user-panel.component.css'
})
export class UserPanelComponent implements OnInit {
  private userService = inject(UserService);
  authService = inject(AuthService);

  // States
  users = signal<UserDto[]>([]);
  totalCount = signal<number>(0);
  pageNumber = signal<number>(1);
  pageSize = signal<number>(10);
  searchTerm = signal<string>('');
  roleFilter = signal<string>('');
  sortBy = signal<string>('createdon');
  sortOrder = signal<'asc' | 'desc'>('desc');
  selectedUser = signal<UserDto | null>(null);
  isLoading = signal<boolean>(false);

  // Computed Properties for Pagination
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.pageNumber() > 1);
  hasNextPage = computed(() => this.pageNumber() < this.totalPages());

  // Search input subject for debounce
  private searchSubject = new Subject<string>();

  ngOnInit(): void {
    this.loadUsers();

    // Configurar debounce para búsqueda
    this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged()
    ).subscribe(value => {
      this.searchTerm.set(value);
      this.pageNumber.set(1);
      this.loadUsers();
    });
  }

  loadUsers(): void {
    this.isLoading.set(true);
    this.userService.getPagedUsers({
      pageNumber: this.pageNumber(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm(),
      roleFilter: this.roleFilter(),
      sortBy: this.sortBy(),
      sortOrder: this.sortOrder()
    }).subscribe({
      next: (result) => {
        this.users.set(result.items);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  onSearch(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchSubject.next(value);
  }

  onRoleFilterChange(value: string): void {
    this.roleFilter.set(value);
    this.pageNumber.set(1);
    this.loadUsers();
  }

  onPageSizeChange(size: number): void {
    this.pageSize.set(size);
    this.pageNumber.set(1);
    this.loadUsers();
  }

  changePage(direction: 'prev' | 'next'): void {
    if (direction === 'prev' && this.hasPreviousPage()) {
      this.pageNumber.update(p => p - 1);
      this.loadUsers();
    } else if (direction === 'next' && this.hasNextPage()) {
      this.pageNumber.update(p => p + 1);
      this.loadUsers();
    }
  }

  toggleSort(field: string): void {
    if (this.sortBy() === field) {
      // Alternar orden
      this.sortOrder.update(order => order === 'asc' ? 'desc' : 'asc');
    } else {
      // Cambiar campo y por defecto descendente para fechas y ascendente para texto
      this.sortBy.set(field);
      this.sortOrder.set(field === 'createdon' ? 'desc' : 'asc');
    }
    this.pageNumber.set(1);
    this.loadUsers();
  }

  selectUser(user: UserDto): void {
    this.selectedUser.set(user);
  }

  closeDetails(): void {
    this.selectedUser.set(null);
  }

  onLogout(): void {
    this.authService.logout();
  }
}

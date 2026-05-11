import { Component, OnInit, signal } from '@angular/core';
import { FormGroup, FormBuilder, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ProductService } from '../../core/services/product-service';


@Component({
  selector: 'app-change-product-status',
  imports: [ReactiveFormsModule, FormsModule],
  templateUrl: './change-product-status.html',
  styleUrl: './change-product-status.scss',
})
export class ChangeProductStatusComponent implements OnInit {

  form!: FormGroup;
  isSubmitting = signal(false);

  statuses = [
    { label: 'Available',    value: 0 },
    { label: 'Out Of Stock', value: 1 },
    { label: 'Discontinued', value: 2 },
    { label: 'Pre Order',    value: 3 },
    { label: 'Back Order',   value: 4 },
    { label: 'Draft',        value: 5 },
  ];

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const productId = this.route.snapshot.paramMap.get('id') ?? '';

    this.form = this.fb.group({
      productId: [{ value: productId, disabled: true }, [Validators.required]],
      newStatus: [null, [Validators.required]],
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSubmitting()) return;
    this.isSubmitting.set(true);

    const productId = this.form.getRawValue().productId;
    const newStatus = Number(this.form.value.newStatus);

    this.productService.changeProductStatus(productId, newStatus).subscribe({
      next: () => this.router.navigate(['/products']),
      error: () => this.isSubmitting.set(false)
    });
  }

  goBack(): void {
    this.router.navigate(['/products']);
  }

  get newStatus() { return this.form.get('newStatus'); }
}
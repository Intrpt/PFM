import {Component, inject} from '@angular/core';
import {MatButton} from "@angular/material/button";
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle
} from "@angular/material/dialog";
import {MatError, MatFormField, MatHint, MatInput, MatLabel} from "@angular/material/input";
import {MatOption} from "@angular/material/core";
import {MatSelect} from "@angular/material/select";
import {AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators} from "@angular/forms";
import { CategoryDto, CategoryRequest, CategoryType } from '@core/models/category.model';

/** Same limit as CategoryModel.NameMaxLength in the backend. */
export const CATEGORY_NAME_MAX_LENGTH = 100;

/** Rejects names that only consist of whitespace (Validators.required lets them pass). */
function notBlank(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value ?? '';
  return value.length > 0 && value.trim().length === 0 ? { blank: true } : null;
}

export interface CategoryData {
  title: string,
  saveButton: string,
  category: CategoryDto | null,
  /** Preset type that the user cannot change, e.g. when created from the transaction dialog. */
  fixedType?: CategoryType
}
@Component({
    imports: [
        MatButton,
        MatDialogActions,
        MatDialogContent,
        MatDialogTitle,
        MatError,
        MatFormField,
        MatHint,
        MatInput,
        MatLabel,
        MatOption,
        MatSelect,
        ReactiveFormsModule
    ],
  selector: 'app-category-dialog',
  styleUrl: './category-dialog.scss',
  templateUrl: './category-dialog.html',
})
export class CategoryDialog {
  private readonly fb = inject(FormBuilder);
  private readonly dialogRef = inject(
    MatDialogRef<CategoryDialog, CategoryRequest>
  );
  protected readonly data =
    inject<CategoryData>(MAT_DIALOG_DATA);

  protected readonly form = this.fb.nonNullable.group({
    name: [
      this.data.category?.name ?? '',
      [Validators.required, notBlank, Validators.maxLength(CATEGORY_NAME_MAX_LENGTH)],
    ],
    type: [
      {
        value: this.data.fixedType ?? this.data.category?.type ?? 'Income',
        disabled: !!this.data.fixedType,
      },
      Validators.required,
    ],
  });

  protected readonly nameMaxLength = CATEGORY_NAME_MAX_LENGTH;

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.dialogRef.close({ ...value, name: value.name.trim() });
  }

  protected cancel(): void {
    this.dialogRef.close();
  }

}

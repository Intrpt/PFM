import {Component, inject} from '@angular/core';
import {MAT_DIALOG_DATA, MatDialogModule} from '@angular/material/dialog';
import {MatButtonModule} from '@angular/material/button';

interface ConfirmationDialogData {
  title: string,
  text: string,
  cancelActionText: string,
  approveActionText: string
}
@Component({
  imports: [
    MatDialogModule,
    MatButtonModule
  ],
  selector: 'app-delete-confirmation-dialog',
  styleUrl: './delete-confirmation-dialog.scss',
  templateUrl: './delete-confirmation-dialog.html',
})
export class DeleteConfirmationDialog {
  protected readonly data = inject<ConfirmationDialogData>(MAT_DIALOG_DATA);
}

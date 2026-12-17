import { Component, input, output } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-button',
  styles: ``,
  templateUrl: './button.component.html',
})
export class ButtonComponent {
  isDisabled = input<boolean>(false);
  isLoading = input<boolean>(false);
  action = output<void>();
  text = input.required<string>();

  clickHandler(){
    this.action.emit();
  }
}

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckstubtextComponent } from './checkstubtext.component';

describe('TransreservemappingComponent', () => {
  let component: CheckstubtextComponent;
  let fixture: ComponentFixture<CheckstubtextComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CheckstubtextComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CheckstubtextComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

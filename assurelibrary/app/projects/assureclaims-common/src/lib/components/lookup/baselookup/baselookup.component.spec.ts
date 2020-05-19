import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { BaselookupComponent } from './baselookup.component';

describe('BaselookupComponent', () => {
  let component: BaselookupComponent;
  let fixture: ComponentFixture<BaselookupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ BaselookupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(BaselookupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TokenAccessSectionComponent } from './token-access-section.component';

describe('TokenAccessSectionComponent', () => {
  let component: TokenAccessSectionComponent;
  let fixture: ComponentFixture<TokenAccessSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TokenAccessSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TokenAccessSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
